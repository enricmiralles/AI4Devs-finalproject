namespace IrregularVerbsWeb.Client.Services.Sincronizacion;

/// <summary>
/// Recibe del servidor los avisos de cambio de las entidades sincronizadas e invalida la caché de los servicios que las guardan
/// (ADR-T-0003). Tiene una implementación por modo de render:
/// <list type="bullet">
/// <item>WebAssembly: <see cref="ReceptorCambiosEntidadesSignalR"/>, conectado al hub de SignalR.</item>
/// <item>Server (circuito): <c>ReceptorCambiosEntidadesServidor</c> del host, suscrito a un canal en memoria del servidor.</item>
/// </list>
/// Lo arranca el componente <c>SincronizacionCache</c> del layout tras el primer render interactivo y solo con sesión.
/// </summary>
public interface IReceptorCambiosEntidades
{
    /// <summary>Empieza a recibir avisos. Se puede llamar más de una vez: solo la primera tiene efecto.</summary>
    Task IniciarAsync();
}
