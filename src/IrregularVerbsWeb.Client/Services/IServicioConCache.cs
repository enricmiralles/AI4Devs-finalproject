namespace IrregularVerbsWeb.Client.Services;

/// <summary>
/// Servicio del cliente que guarda en caché datos generales o maestros (los que se reutilizan en varias páginas). La caché
/// vive lo mismo que la instancia del servicio: la petición del prerender, el circuito de Server o la pestaña en WebAssembly.
/// Lo que el prerender deja en ella llega a la instancia interactiva con <c>RegisterPersistentService</c> (ver
/// <see cref="RegistroServiciosCliente"/>). Se vacía al cerrar sesión (<c>NavMenu</c>) y tras las escrituras que la dejan
/// desactualizada.
/// </summary>
public interface IServicioConCache
{
    /// <summary>Vacía la caché: la siguiente consulta vuelve a llamar a la API.</summary>
    void LimpiarCache();
}
