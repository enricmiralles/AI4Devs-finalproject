using MediatR;
using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Tareas.IRepositories;
using IrregularVerbs.DTO.Tareas;
using TareaDominio = IrregularVerbs.Domain.Tareas.Tarea;

namespace IrregularVerbs.Application.Tareas.Commands
{
    /// <summary>
    /// Da de alta una tarea. Basta con tener sesión. Si el cliente asignado era potencial, pasa a activo: lo hace el agregado Cliente
    /// al atender el evento <c>TareaCreadaEvent</c>, en la misma transacción.
    /// </summary>
    [RequiereUsuario]
    public class CrearTareaCommand : IRequest<TareaDTO>
    {
        public CrearTareaCommand(GuardarTareaRequest datos)
        {
            this.Datos = datos;
        }

        public GuardarTareaRequest Datos { get; private set; }
    }

    public class CrearTareaCommandHandler : IRequestHandler<CrearTareaCommand, TareaDTO>
    {
        private readonly IRepositoryTarea repositoryTarea;

        public CrearTareaCommandHandler(IRepositoryTarea repositoryTarea)
        {
            this.repositoryTarea = repositoryTarea;
        }

        public async Task<TareaDTO> Handle(CrearTareaCommand request, CancellationToken cancellationToken)
        {
            // Las reglas (nombre, estado, cliente indicado) las comprueba la entidad; que el cliente exista, el repositorio.
            var tarea = new TareaDominio(request.Datos.Nombre, request.Datos.Estado, request.Datos.IdCliente);

            await this.repositoryTarea.Add(tarea, cancellationToken);

            return tarea.ADto();
        }
    }
}
