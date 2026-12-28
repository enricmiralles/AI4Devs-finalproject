using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Cursos.IRepositories;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Rondas.IRepositories;
using IrregularVerbs.Domain.Cursos;
using IrregularVerbs.Domain.Rondas;
using IrregularVerbs.DTO.Rondas;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using MediatR;

namespace IrregularVerbs.Application.Rondas.Queries
{
    /// <summary>
    /// Las rondas de un curso propio, de la más reciente a la más antigua por fecha de inicio y, con la misma fecha, la creada
    /// más tarde primero.
    /// </summary>
    [AuthorizeActions(Rol.Profesor)]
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

            if (curso is null || curso.ProfesorId != idUsuario)
            {
                throw new ValidationException("CursoNoEncontrado", string.Empty, null);
            }

            List<Ronda> rondas = await repositorioRonda.ListarPorCursoAsync(curso.Id, cancellationToken);
            DateOnly hoy = fecha.Hoy();

            return rondas
                .OrderByDescending(r => r.FechaInicio)
                .ThenByDescending(r => r.Id)
                .Select(r => new RondaResumenDTO().Rellenar(r, hoy, curso.Finalizado))
                .ToList();
        }
    }
}
