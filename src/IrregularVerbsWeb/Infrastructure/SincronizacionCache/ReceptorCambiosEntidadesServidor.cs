using IrregularVerbs.Infrastructure.SincronizacionCache;
using IrregularVerbsWeb.Client.Services.Sincronizacion;

namespace IrregularVerbsWeb.InfrastructureWeb.SincronizacionCache;

/// <summary>
/// Receptor de los circuitos de Blazor Server (scoped: uno por circuito; en el prerender no se arranca). El circuito ya se
/// ejecuta en el servidor, así que no se conecta al hub de SignalR: se suscribe al canal en memoria
/// (<see cref="CanalCambiosEntidadesLocal"/>) con un id propio, que <see cref="ConexionSincronizacion"/> envía en las llamadas a
/// la API para no recibir sus propios cambios (ADR-T-0003). Se da de baja al cerrarse el circuito (fin del scope).
/// </summary>
/// <remarks>
/// El aviso llega en el hilo de la petición que hizo el cambio, no en el del circuito: solo vacía la caché (asignaciones a
/// <c>null</c>) y no toca componentes, así que no necesita pasar por su dispatcher.
/// </remarks>
public sealed class ReceptorCambiosEntidadesServidor : IReceptorCambiosEntidades, IDisposable
{
    private readonly CanalCambiosEntidadesLocal canal;
    private readonly InvalidadorCaches invalidador;
    private readonly ConexionSincronizacion conexion;
    private IDisposable? suscripcion;

    public ReceptorCambiosEntidadesServidor(CanalCambiosEntidadesLocal canal, InvalidadorCaches invalidador, ConexionSincronizacion conexion)
    {
        this.canal = canal;
        this.invalidador = invalidador;
        this.conexion = conexion;
    }

    public Task IniciarAsync()
    {
        if (this.suscripcion is null)
        {
            string id = $"circuito-{Guid.NewGuid():N}";
            this.suscripcion = this.canal.Suscribir(id, this.invalidador.Aplicar);
            this.conexion.Id = id;
        }

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        this.suscripcion?.Dispose();
        this.suscripcion = null;
        this.conexion.Id = null;
    }
}
