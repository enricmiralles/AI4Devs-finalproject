using MediatR;
using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Tareas.IRepositories;
using IrregularVerbs.DTO.Tareas;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbs.Application.Tareas.Commands
{
    /// <summary>Cambia el nombre, el estado y el cliente de una tarea. Basta con tener sesión.</summary>
    [RequiereUsuario]
    public class ActualizarTareaCommand : IRequest<TareaDTO>
    {
        public ActualizarTareaCommand(long id, GuardarTareaRequest datos)
        {
            this.Id = id;
            this.Datos = datos;
        }

        public long Id { get; private set; }

        public GuardarTareaRequest Datos { get; private set; }
    }

    public class ActualizarTareaCommandHandler : IRequestHandler<ActualizarTareaCommand, TareaDTO>
    {
        private readonly IRepositoryTarea repositoryTarea;

        public ActualizarTareaCommandHandler(IRepositoryTarea repositoryTarea)
        {
            this.repositoryTarea = repositoryTarea;
        }

        public async Task<TareaDTO> Handle(ActualizarTareaCommand request, CancellationToken cancellationToken)
        {
            var tarea = await this.repositoryTarea.Obtener(request.Id, cancellationToken)
                ?? throw new ValidationException("TareaNoEncontrada", string.Empty, null);

            tarea.Editar(request.Datos.Nombre, request.Datos.Estado, request.Datos.IdCliente);

            await this.repositoryTarea.SaveChangesAsync(cancellationToken);

            return tarea.ADto();
        }
    }
}
