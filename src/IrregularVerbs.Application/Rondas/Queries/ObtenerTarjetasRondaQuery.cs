using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Cursos;
using IrregularVerbs.Application.Cursos.IRepositories;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Rondas.IRepositories;
using IrregularVerbs.Application.Verbos;
using IrregularVerbs.Application.Verbos.IRepositories;
using IrregularVerbs.Domain.Cursos;
using IrregularVerbs.Domain.Rondas;
using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.DTO.Rondas;
using IrregularVerbs.Shared.Exceptions;
using MediatR;

namespace IrregularVerbs.Application.Rondas.Queries
{
    /// <summary>
    /// Los verbos de una ronda, para estudiarlos: su profesora ve cualquiera de sus rondas y una alumna, las empezadas y con
    /// verbos de su curso. Lo que no puede ver se trata como inexistente. Sin rol: el filtro es por la persona.
    /// </summary>
    [RequiereUsuario]
    [TransactionLevel(Level = TransactionLevel.None)]
    public record ObtenerTarjetasRondaQuery(int IdRonda) : IRequest<RondaTarjetasDTO>;

    public class ObtenerTarjetasRondaQueryHandler(
        IRepositoryCurso repositorioCurso,
        IRepositoryRonda repositorioRonda,
        IRepositoryVerbo repositorioVerbo,
        ICurrentUser currentUser,
        IFechaPlataforma fecha) : IRequestHandler<ObtenerTarjetasRondaQuery, RondaTarjetasDTO>
    {
        public async Task<RondaTarjetasDTO> Handle(ObtenerTarjetasRondaQuery request, CancellationToken cancellationToken)
        {
            int idUsuario = await currentUser.GetUserId(cancellationToken);
            Ronda? ronda = await repositorioRonda.ObtenerAsync(request.IdRonda, cancellationToken);
            Curso? curso = ronda is null ? null : await repositorioCurso.ObtenerAsync(ronda.CursoId, cancellationToken);
            PapelEnCurso papel = await curso.PapelAsync(idUsuario, currentUser);

            if (ronda is null || curso is null || papel == PapelEnCurso.Ninguno)
            {
                throw NoEncontrada();
            }

            DateOnly hoy = fecha.Hoy();

            if (papel == PapelEnCurso.Alumno && !ronda.VisibleParaAlumno(hoy, curso.Finalizado))
            {
                throw NoEncontrada();
            }

            List<Verbo> verbos = await repositorioVerbo.ListarPorIdsAsync(
                ronda.Verbos.Select(v => v.VerboId).ToList(), cancellationToken);

            var tarjetas = new RondaTarjetasDTO
            {
                CursoId = curso.Id,
                CursoNombre = curso.Nombre,
                Verbos = verbos.Select(v => v.ADto()).ToList(),
            };

            return tarjetas.Rellenar(ronda, hoy, curso.Finalizado);
        }

        private static ValidationException NoEncontrada() => new("RondaNoEncontrada", string.Empty, null);
    }
}
