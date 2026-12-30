using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Cursos;
using IrregularVerbs.Application.Cursos.IRepositories;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Rondas.IRepositories;
using IrregularVerbs.Domain.Cursos;
using IrregularVerbs.Domain.Rondas;
using IrregularVerbs.DTO.Rondas;
using IrregularVerbs.Shared.Exceptions;
using MediatR;

namespace IrregularVerbs.Application.Rondas.Queries
{
    /// <summary>
    /// Las rondas de un curso propio, de la más reciente a la más antigua por fecha de inicio y, con la misma fecha, la creada
    /// más tarde primero. Su profesora las ve todas y una alumna, las empezadas y con verbos. Sin rol: el filtro es por la
    /// persona.
    /// </summary>
    [RequiereUsuario]
    [TransactionLevel(Level = TransactionLevel.None)]
    public record ListarRondasCursoQuery(int IdCurso) : IRequest<List<RondaResumenDTO>>;

    public class ListarRondasCursoQueryHandler(
        IRepositoryCurso repositorioCurso,
        IRepositoryRonda repositorioRonda,
        ICurrentUser currentUser,
        IFechaPlataforma fecha) : IRequestHandler<ListarRondasCursoQuery, List<RondaResumenDTO>>
    {
        public async Task<List<RondaResumenDTO>> Handle(ListarRondasCursoQuery request, CancellationToken cancellationToken)
        {
            int idUsuario = await currentUser.GetUserId(cancellationToken);
            Curso? curso = await repositorioCurso.ObtenerAsync(request.IdCurso, cancellationToken);

            PapelEnCurso papel = await curso.PapelAsync(idUsuario, currentUser);

            if (curso is null || papel == PapelEnCurso.Ninguno)
            {
                throw new ValidationException("CursoNoEncontrado", string.Empty, null);
            }

            List<Ronda> rondas = await repositorioRonda.ListarPorCursoAsync(curso.Id, cancellationToken);
            DateOnly hoy = fecha.Hoy();

            return rondas
                .Where(r => papel == PapelEnCurso.Profesor || r.VisibleParaAlumno(hoy, curso.Finalizado))
                .OrderByDescending(r => r.FechaInicio)
                .ThenByDescending(r => r.Id)
                .Select(r => new RondaResumenDTO().Rellenar(r, hoy, curso.Finalizado))
                .ToList();
        }
    }
}
