using IrregularVerbs.DTO.SignalR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using OpenIddict.Validation.AspNetCore;

namespace IrregularVerbs.Infrastructure.SignalR
{
    /// <summary>
    /// Hub de SignalR de la aplicación (<c>/IrregularVerbsHub</c>). Se mantiene para proyectos que requieran comunicación en tiempo real (SignalR); inicialmente no se usa.
    /// </summary>
    [Authorize(AuthenticationSchemes = OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme)]
    public class IrregularVerbsHub : Hub
    {
        private UserHubClientsService userHubClientsService;

        public IrregularVerbsHub(UserHubClientsService users)
        {
            this.userHubClientsService = users;
        }

        public override Task OnConnectedAsync()
        {
            if (Context.User?.Identity?.IsAuthenticated == true)
            {
                this.userHubClientsService.AddUser(new UserConnection(this.Context.ConnectionId, this.Context.User.Identity.Name));
            }

            // else
            // {
            //     this.userHubClientsService.AddUser(new UserConnection(this.Context.ConnectionId, ""));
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
