using IrregularVerbs.DTO.SignalR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace IrregularVerbs.Infrastructure.SignalR
{
    /// <summary>
    /// Hub de SignalR de la aplicación (<c>/IrregularVerbsHub</c>, <see cref="ContratoSincronizacionCache.RutaHub"/>). Lo usan los
    /// clientes WebAssembly para recibir los avisos de cambio de las entidades que guardan en caché (ADR-T-0002,
    /// <c>NotificadorCambiosEntidades</c>) y se conserva para otras notificaciones en tiempo real. Exige sesión: la cookie del
    /// navegador o un token Bearer, igual que la API.
    /// </summary>
    [Authorize(AuthenticationSchemes = "Identity.Application,Bearer")]
    public class IrregularVerbsHub : Hub
    {
        private UserHubClientsService userHubClientsService;
        private readonly TimeProvider timeProvider;

        public IrregularVerbsHub(UserHubClientsService users, TimeProvider timeProvider)
        {
            this.userHubClientsService = users;
            this.timeProvider = timeProvider;
        }

        public override Task OnConnectedAsync()
        {
            if (Context.User?.Identity?.IsAuthenticated == true)
            {
                this.userHubClientsService.AddUser(new UserConnection(this.Context.ConnectionId, this.Context.User.Identity.Name, this.timeProvider.GetLocalNow().DateTime));
            }

            // else
            // {
            //     this.userHubClientsService.AddUser(new UserConnection(this.Context.ConnectionId, "", this.timeProvider.GetLocalNow().DateTime));
            // }

            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            this.userHubClientsService.RemoveByConnectionId(this.Context.ConnectionId);
            return base.OnDisconnectedAsync(exception);
        }
    }
}
