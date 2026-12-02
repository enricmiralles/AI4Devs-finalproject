using IrregularVerbs.Domain.Common.Events;
using MediatR;
using IrregularVerbs.Application.Clientes.IRepositories;
using IrregularVerbs.Domain.Tareas.Events;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbs.Application.Clientes.EventHandlers
{
    /// <summary>
    /// Una tarea nueva activa al cliente asignado si era potencial. Se ejecuta con el <c>DbContext</c> y la transacción del command que
    /// creó la tarea, después de guardarla (evento de la rama "no borrada"), así que guarda sus propios cambios.
    /// </summary>
    public class TareaCreadaEventHandler : INotificationHandler<DomainEventNotification<TareaCreadaEvent>>
    {
        private readonly IRepositoryCliente repositoryCliente;

        public TareaCreadaEventHandler(IRepositoryCliente repositoryCliente)
        {
            this.repositoryCliente = repositoryCliente;
        }

        public async Task Handle(DomainEventNotification<TareaCreadaEvent> notification, CancellationToken cancellationToken)
        {
            var cliente = await this.repositoryCliente.Obtener(notification.DomainEvent.IdCliente, cancellationToken)
                ?? throw new ValidationException("ClienteNoEncontrado", string.Empty, null);

            if (cliente.ActivarSiEsPotencial())
            {
                await this.repositoryCliente.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
