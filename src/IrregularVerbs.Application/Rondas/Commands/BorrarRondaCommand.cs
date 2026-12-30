using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Cursos.IRepositories;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Rondas.IRepositories;
using IrregularVerbs.Domain.Rondas;
using IrregularVerbs.DTO.Rondas;
using IrregularVerbs.Shared;
using MediatR;

namespace IrregularVerbs.Application.Rondas.Commands
{
    /// <summary>
    /// El profesor borra una ronda suya con todo lo hecho en ella. Si tiene actividad y no está confirmado, no la borra y
    /// devuelve el aviso.
    /// </summary>
    [AuthorizeActions(Rol.Profesor)]
    public record BorrarRondaCommand(int IdRonda, bool Confirmado) : IRequest<ResultadoRondaDTO>;

    public class BorrarRondaCommandHandler(
        IRepositoryCurso repositorioCurso,
        IRepositoryRonda repositorioRonda,
        IEnumerable<IProveedorActividadRonda> proveedoresActividad,
        ICurrentUser currentUser) : IRequestHandler<BorrarRondaCommand, ResultadoRondaDTO>
    {
        public async Task<ResultadoRondaDTO> Handle(BorrarRondaCommand request, CancellationToken cancellationToken)
        {
            int idUsuario = await currentUser.GetUserId(cancellationToken);
            Ronda ronda = await RondaModificable.ObtenerAsync(
                repositorioRonda, repositorioCurso, request.IdRonda, idUsuario, cancellationToken);

            if (!request.Confirmado)
            {
                ActividadRonda actividad = await proveedoresActividad.SumarAsync(ronda.Id, cancellationToken);

                if (actividad.Practicas > 0 || actividad.Pruebas > 0)
                {
                    return new ResultadoRondaDTO
                    {
                        Aviso = new AvisoRondaDTO
                        {
                            Practicas = actividad.Practicas,
                            Pruebas = actividad.Pruebas,
                            AlumnosConPruebas = actividad.AlumnosConPruebas,
                        },
                    };
                }
            }

            ronda.PrepararBorrado();
            await repositorioRonda.BorrarAsync(ronda, cancellationToken);

            return new ResultadoRondaDTO { Realizado = true };
        }
    }
}
