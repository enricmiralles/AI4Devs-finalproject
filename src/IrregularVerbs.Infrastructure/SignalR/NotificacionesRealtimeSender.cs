using IrregularVerbs.Application.SignalR;
using IrregularVerbs.DTO.SignalR;
using Microsoft.AspNetCore.SignalR;
using System.Threading;
using System.Threading.Tasks;

namespace IrregularVerbs.Infrastructure.SignalR
{
    /// <summary>
    /// Envía notificaciones (<c>ReceiveNotification</c>) a las conexiones de SignalR de un usuario. Se mantiene para proyectos que requieran comunicación en tiempo real (SignalR); inicialmente no se usa.
    /// </summary>
    public class NotificacionesRealtimeSender : INotificacionesRealtimeSender
    {
        private readonly IHubContext<IrregularVerbsHub> hubContext;
        private readonly UserHubClientsService userHubClientsService;

        public NotificacionesRealtimeSender(
            IHubContext<IrregularVerbsHub> hubContext,
            UserHubClientsService userHubClientsService)
        {
            this.hubContext = hubContext;
            this.userHubClientsService = userHubClientsService;
        }

        public async Task<bool> TrySendToUserAsync(string username, NotificacionRealtimeDto dto, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return false;
            }

            var connectionIds = this.userHubClientsService.GetConnectionIdsByUser(username);
            if (connectionIds == null || connectionIds.Count == 0)
            {
                return false;
            }

            // El front debe escuchar este método
            await this.hubContext.Clients.Clients(connectionIds).SendAsync("ReceiveNotification", dto, ct);
            return true;
        }

        
    }
}
