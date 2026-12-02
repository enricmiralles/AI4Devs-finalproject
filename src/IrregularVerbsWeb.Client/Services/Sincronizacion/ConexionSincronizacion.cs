namespace IrregularVerbsWeb.Client.Services.Sincronizacion;

/// <summary>
/// Identificador de la conexión de sincronización de la caché de esta pestaña (WebAssembly) o de este circuito (Server), o
/// <c>null</c> si no está conectada. <see cref="ApiServiceBase"/> lo envía en la cabecera
/// <c>X-Conexion-Sincronizacion</c> (<c>ContratoSincronizacionCache.CabeceraConexion</c>) para que el servidor no avise a
/// quien hizo el cambio. Es un objeto aparte del receptor (<see cref="IReceptorCambiosEntidades"/>) porque el receptor
/// depende de los servicios con caché y estos, de él: así no hay dependencia circular. Singleton en WebAssembly y scoped en
/// el host, igual que los servicios con caché.
/// </summary>
public sealed class ConexionSincronizacion
{
    public string? Id { get; set; }
}
