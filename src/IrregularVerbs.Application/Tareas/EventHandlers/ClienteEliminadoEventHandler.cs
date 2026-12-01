using IrregularVerbs.Domain.Common.Events;
using MediatR;
using IrregularVerbs.Application.Tareas.IRepositories;
using IrregularVerbs.Domain.Clientes.Events;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbs.Application.Tareas.EventHandlers
{
    /// <summary>
    /// Un cliente con tareas asignadas no se puede borrar. Es un evento de borrado: se publica antes del <c>DELETE</c>, así que al
    /// rechazarlo no llega a ejecutarse, y el handler no llama a <c>SaveChanges</c>.
    /// </summary>
    public class ClienteEliminadoEventHandler : INotificationHandler<DomainEventNotification<ClienteEliminadoEvent>>
    {
        private readonly IRepositoryTarea repositoryTarea;

        public ClienteEliminadoEventHandler(IRepositoryTarea repositoryTarea)
        {
            this.repositoryTarea = repositoryTarea;
        }

        public async Task Handle(DomainEventNotification<ClienteEliminadoEvent> notification, CancellationToken cancellationToken)
        {
            if (await this.repositoryTarea.ExistenParaCliente(notification.DomainEvent.IdCliente, cancellationToken))
            {
                throw new ValidationException("ClienteConTareas", string.Empty, null);
            }
        }
    }
}
