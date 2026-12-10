using IrregularVerbs.Shared;

namespace IrregularVerbsWeb.Client.Services;

/// <summary>
/// Servicio del cliente que guarda en caché datos generales o maestros (los que se reutilizan en varias páginas). La caché
/// vive lo mismo que la instancia del servicio: la petición del prerender, el circuito de Server o la pestaña en WebAssembly.
/// Lo que el prerender deja en ella llega a la instancia interactiva con <c>RegisterPersistentService</c> (ver
/// <see cref="RegistroServiciosCliente"/>). Se vacía al cerrar sesión (<c>NavMenu</c>) y tras las escrituras que la dejan
/// desactualizada, también las de otras personas si la entidad está sincronizada (<see cref="EntidadesSincronizadas"/>).
/// </summary>
public interface IServicioConCache
{
    /// <summary>
    /// Entidades guardadas en esta caché cuyos cambios avisa el servidor (ADR-T-0003): al recibir el aviso de una de ellas se
    /// llama a <see cref="LimpiarCache"/>. Vacía si la caché no se sincroniza (solo se vacía tras las escrituras propias y al
    /// cerrar sesión).
    /// </summary>
    IReadOnlyCollection<EntidadSincronizada> EntidadesSincronizadas { get; }

    /// <summary>Vacía la caché: la siguiente consulta vuelve a llamar a la API.</summary>
    void LimpiarCache();
}
