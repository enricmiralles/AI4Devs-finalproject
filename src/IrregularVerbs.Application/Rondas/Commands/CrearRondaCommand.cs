using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Cursos.IRepositories;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Rondas.IRepositories;
using IrregularVerbs.Application.Verbos.IRepositories;
using IrregularVerbs.Domain.Cursos;
using IrregularVerbs.Domain.Rondas;
using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.DTO.Rondas;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using MediatR;

namespace IrregularVerbs.Application.Rondas.Commands
{
    /// <summary>El profesor crea una ronda en un curso suyo sin finalizar. Devuelve su id.</summary>
    [AuthorizeActions(Rol.Profesor)]
    public record CrearRondaCommand(int IdCurso, CrearRondaRequest? Datos) : IRequest<int>;

    public class CrearRondaCommandHandler(
        IRepositoryCurso repositorioCurso,
        IRepositoryVerbo repositorioVerbo,
        IRepositoryRonda repositorioRonda,
        ICurrentUser currentUser) : IRequestHandler<CrearRondaCommand, int>
    {
        public async Task<int> Handle(CrearRondaCommand request, CancellationToken cancellationToken)
        {
            int idUsuario = await currentUser.GetUserId(cancellationToken);
            Curso? curso = await repositorioCurso.ObtenerAsync(request.IdCurso, cancellationToken);

            if (curso is null || curso.ProfesorId != idUsuario)
            {
                throw Error("CursoNoEncontrado");
            }

            if (curso.Finalizado)
            {
                throw Error("CursoFinalizado");
            }

            // Sin datos: el cuerpo de la petición no se ha podido leer (p. ej. un máximo con decimales).
            CrearRondaRequest datos = request.Datos ?? throw Error("RondaDatosNoValidos");

            var ronda = new Ronda(
                curso.Id, datos.Nombre, datos.FechaInicio, datos.FechaFin, datos.MaximoVerbosPrueba, datos.IdsVerbos);

            List<int> ids = ronda.Verbos.Select(v => v.VerboId).ToList();
            List<Verbo> verbos = await repositorioVerbo.ListarPorIdsAsync(ids, cancellationToken);

            if (verbos.Count(v => v.Activo) != ids.Count)
            {
                throw Error("RondaVerboNoDisponible");
            }

            if (await repositorioRonda.ExisteNombreAsync(curso.Id, ronda.NombreNormalizado, cancellationToken))
            {
                throw Error("RondaNombreRepetido");
            }

            return await repositorioRonda.GuardarNuevaAsync(ronda, cancellationToken);
        }

        private static ValidationException Error(string codigo) => new(codigo, string.Empty, null);
    }
}
