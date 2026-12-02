using IrregularVerbs.Application.SincronizacionCache;
using IrregularVerbs.DTO.SignalR;
using IrregularVerbs.Infrastructure.SignalR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace IrregularVerbs.Infrastructure.SincronizacionCache
{
    /// <inheritdoc cref="INotificadorCambiosEntidades"/>
    /// <remarks>
    /// Avisa por dos vías, excluyendo en las dos la conexión que hizo la petición (cabecera
    /// <see cref="ContratoSincronizacionCache.CabeceraConexion"/>):
    /// <list type="bullet">
    /// <item>A los clientes WebAssembly, con el hub de SignalR (<see cref="IrregularVerbsHub"/>), solo si <c>SignalR:Enabled</c>.</item>
    /// <item>A los circuitos de Blazor Server de este proceso, con <see cref="CanalCambiosEntidadesLocal"/>.</item>
    /// </list>
    /// Con varias instancias del servidor, cada una solo avisa a sus propias conexiones (no hay backplane).
    /// </remarks>
    public sealed class NotificadorCambiosEntidades : INotificadorCambiosEntidades
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly CanalCambiosEntidadesLocal canalLocal;
        private readonly IServiceProvider serviceProvider;
        private readonly ILogger<NotificadorCambiosEntidades> logger;

        public NotificadorCambiosEntidades(
            IHttpContextAccessor httpContextAccessor,
            CanalCambiosEntidadesLocal canalLocal,
            IServiceProvider serviceProvider,
            ILogger<NotificadorCambiosEntidades> logger)
        {
            this.httpContextAccessor = httpContextAccessor;
            this.canalLocal = canalLocal;
            this.serviceProvider = serviceProvider;
            this.logger = logger;
        }

        public async Task NotificarAsync(CambioEntidadDto cambio, CancellationToken cancellationToken)
        {
            string? origen = this.httpContextAccessor.HttpContext?.Request.Headers[ContratoSincronizacionCache.CabeceraConexion].FirstOrDefault();
            if (string.IsNullOrWhiteSpace(origen))
            {
                origen = null;
            }

            this.canalLocal.Publicar(cambio, origen);

            // El hub solo está registrado con SignalR:Enabled.
            var hub = this.serviceProvider.GetService<IHubContext<IrregularVerbsHub>>();
            if (hub is null)
            {
                return;
            }

            try
            {
                IClientProxy destinatarios = origen is null ? hub.Clients.All : hub.Clients.AllExcept(origen);
                await destinatarios.SendAsync(ContratoSincronizacionCache.MetodoEntidadCambiada, cambio, cancellationToken);
            }
            catch (Exception ex)
            {
                // El cambio ya está confirmado: si el aviso falla, los clientes lo verán en su siguiente carga completa.
                this.logger.LogWarning(ex, "No se ha podido avisar por SignalR del cambio de {Entidad} {Id}.", cambio.Entidad, cambio.Id);
            }
        }
    }
}
