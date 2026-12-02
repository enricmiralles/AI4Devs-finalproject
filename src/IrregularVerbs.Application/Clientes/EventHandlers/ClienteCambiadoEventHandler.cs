using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.SincronizacionCache;
using IrregularVerbs.Domain.Clientes.Events;
using IrregularVerbs.Domain.Common.Events;
using IrregularVerbs.DTO.SignalR;
using IrregularVerbs.Shared;
using MediatR;

namespace IrregularVerbs.Application.Clientes.EventHandlers
{
    /// <summary>
    /// Avisa a los clientes conectados de que la caché de clientes ha quedado desactualizada (ADR-T-0002). No envía nada dentro de
    /// la transacción: encola el aviso como acción post-commit, así que si el command falla (p. ej. un borrado que rechaza
    /// <c>ClienteEliminadoEventHandler</c>) no se avisa. No llama a <c>SaveChanges</c>, así que sirve también para la baja, que
    /// se publica antes del <c>DELETE</c>.
    /// </summary>
    public class ClienteCambiadoEventHandler : INotificationHandler<DomainEventNotification<ClienteCambiadoEvent>>
    {
        private readonly IAccionesPostCommit accionesPostCommit;
        private readonly INotificadorCambiosEntidades notificador;

        public ClienteCambiadoEventHandler(IAccionesPostCommit accionesPostCommit, INotificadorCambiosEntidades notificador)
        {
            this.accionesPostCommit = accionesPostCommit;
            this.notificador = notificador;
        }

        public Task Handle(DomainEventNotification<ClienteCambiadoEvent> notification, CancellationToken cancellationToken)
        {
            // El id se lee ahora: en un alta el evento se publica después de guardar, con el id ya asignado.
            var cambio = new CambioEntidadDto
            {
                Entidad = EntidadSincronizada.Clientes,
                Id = notification.DomainEvent.IdCliente,
                Tipo = notification.DomainEvent.Tipo,
            };

            this.accionesPostCommit.Encolar(ct => this.notificador.NotificarAsync(cambio, ct));

            return Task.CompletedTask;
        }
    }
}
