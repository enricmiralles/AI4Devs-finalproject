using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Cursos.IRepositories;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Rondas.IRepositories;
using IrregularVerbs.Application.Verbos;
using IrregularVerbs.Application.Verbos.IRepositories;
using IrregularVerbs.Domain.Cursos;
using IrregularVerbs.Domain.Rondas;
using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.DTO.Rondas;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using MediatR;

namespace IrregularVerbs.Application.Rondas.Queries
{
    /// <summary>Una ronda de un curso propio, con sus verbos y los nuevos señalados.</summary>
    [AuthorizeActions(Rol.Profesor)]
    [TransactionLevel(Level = TransactionLevel.None)]
    public record ObtenerRondaQuery(int IdRonda) : IRequest<RondaDetalleDTO>;

    public class ObtenerRondaQueryHandler(
        IRepositoryCurso repositorioCurso,
        IRepositoryRonda repositorioRonda,
        IRepositoryVerbo repositorioVerbo,
        IEnumerable<IProveedorActividadRonda> proveedoresActividad,
        ICurrentUser currentUser,
        IFechaPlataforma fecha) : IRequestHandler<ObtenerRondaQuery, RondaDetalleDTO>
    {
        public async Task<RondaDetalleDTO> Handle(ObtenerRondaQuery request, CancellationToken cancellationToken)
        {
            int idUsuario = await currentUser.GetUserId(cancellationToken);
            Ronda? ronda = await repositorioRonda.ObtenerAsync(request.IdRonda, cancellationToken);
            Curso? curso = ronda is null ? null : await repositorioCurso.ObtenerAsync(ronda.CursoId, cancellationToken);

            if (ronda is null || curso is null || curso.ProfesorId != idUsuario)
            {
                throw new ValidationException("RondaNoEncontrada", string.Empty, null);
            }

            // Lo que es nuevo depende de las demás rondas del curso: se calcula en cada consulta.
            List<Ronda> delCurso = await repositorioRonda.ListarPorCursoAsync(curso.Id, cancellationToken);
            IReadOnlySet<int> nuevos = ronda.VerbosNuevos(delCurso);
            List<Verbo> verbos = await repositorioVerbo.ListarPorIdsAsync(
                ronda.Verbos.Select(v => v.VerboId).ToList(), cancellationToken);

            ActividadRonda actividad = await proveedoresActividad.SumarAsync(ronda.Id, cancellationToken);

            var detalle = new RondaDetalleDTO
            {
                CursoId = curso.Id,
                CursoNombre = curso.Nombre,
                CursoFinalizado = curso.Finalizado,
                TotalPracticas = actividad.Practicas,
                TotalPruebas = actividad.Pruebas,
                Verbos = verbos
                    .Select(v => new VerboRondaDTO { Verbo = v.ADto(), EsNuevo = nuevos.Contains(v.Id), Activo = v.Activo })
                    .ToList(),
            };

            return detalle.Rellenar(ronda, fecha.Hoy(), curso.Finalizado);
        }
    }
}
