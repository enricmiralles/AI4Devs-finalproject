using IrregularVerbs.DTO.SignalR;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Logging;

namespace IrregularVerbsWeb.Client.Services.Sincronizacion;

/// <summary>
/// Receptor de WebAssembly (singleton, uno por pestaña): se conecta al hub de SignalR
/// (<see cref="ContratoSincronizacionCache.RutaHub"/>) con la cookie de la sesión e invalida la caché al recibir
/// <see cref="ContratoSincronizacionCache.MetodoEntidadCambiada"/>. Si no consigue conectar (SignalR desactivado, sin sesión,
/// servidor caído) lo reintenta unas pocas veces y después desiste: la caché sigue funcionando, solo que sin avisos hasta la
/// siguiente carga completa. Una vez conectado, se reconecta solo y, al reconectar, invalida todas las cachés sincronizadas.
/// </summary>
public sealed class ReceptorCambiosEntidadesSignalR : IReceptorCambiosEntidades, IAsyncDisposable
{
    private static readonly TimeSpan[] EsperasEntreIntentos = [TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(30)];

    private readonly NavigationManager navigation;
    private readonly InvalidadorCaches invalidador;
    private readonly ConexionSincronizacion conexion;
    private readonly ILogger<ReceptorCambiosEntidadesSignalR> logger;
    private HubConnection? hub;

    public ReceptorCambiosEntidadesSignalR(
        NavigationManager navigation,
        InvalidadorCaches invalidador,
        ConexionSincronizacion conexion,
        ILogger<ReceptorCambiosEntidadesSignalR> logger)
    {
        this.navigation = navigation;
        this.invalidador = invalidador;
        this.conexion = conexion;
        this.logger = logger;
    }

    public Task IniciarAsync()
    {
        if (this.hub is not null)
        {
            return Task.CompletedTask;
        }

        this.hub = new HubConnectionBuilder()
            .WithUrl(this.navigation.ToAbsoluteUri(ContratoSincronizacionCache.RutaHub.TrimStart('/')))
            .WithAutomaticReconnect()
            .Build();

        this.hub.On<CambioEntidadDto>(ContratoSincronizacionCache.MetodoEntidadCambiada, this.invalidador.Aplicar);

        // Durante el corte no hay id: las llamadas a la API no se identifican y el servidor avisaría también a esta pestaña
        // (inofensivo: solo vacía una caché que ya se vació al recibir la respuesta).
        this.hub.Reconnecting += _ =>
        {
            this.conexion.Id = null;
            return Task.CompletedTask;
        };
        this.hub.Reconnected += idConexion =>
        {
            this.conexion.Id = idConexion;
            this.invalidador.InvalidarSincronizadas();
            return Task.CompletedTask;
        };
        this.hub.Closed += _ =>
        {
            this.conexion.Id = null;
            return Task.CompletedTask;
        };

        // Sin esperar: la página no tiene que esperar a la conexión.
        _ = this.ConectarAsync(this.hub);

        return Task.CompletedTask;
    }

    public async ValueTask DisposeAsync()
    {
        if (this.hub is not null)
        {
            await this.hub.DisposeAsync();
        }
    }

    private async Task ConectarAsync(HubConnection conexionHub)
    {
        for (int intento = 0; ; intento++)
        {
            try
            {
                await conexionHub.StartAsync();
                this.conexion.Id = conexionHub.ConnectionId;
                return;
            }
            catch (Exception ex) when (intento < EsperasEntreIntentos.Length)
            {
                this.logger.LogDebug(ex, "No se ha podido conectar al hub de sincronización de la caché; se reintenta.");
                await Task.Delay(EsperasEntreIntentos[intento]);
            }
            catch (Exception ex)
            {
                this.logger.LogWarning(ex, "No se ha podido conectar al hub de sincronización de la caché: no se recibirán avisos de cambios.");
                return;
            }
        }
    }
}
