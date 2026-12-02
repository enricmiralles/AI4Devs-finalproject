using IrregularVerbs.DTO.SignalR;

namespace IrregularVerbsWeb.Client.Services.Sincronizacion;

/// <summary>
/// Aplica un aviso de cambio a los servicios con caché (<see cref="IServicioConCache"/>) que guardan esa entidad
/// (<see cref="IServicioConCache.EntidadesSincronizadas"/>). Lo usan las dos implementaciones de
/// <see cref="IReceptorCambiosEntidades"/>.
/// </summary>
public sealed class InvalidadorCaches
{
    private readonly IEnumerable<IServicioConCache> servicios;

    public InvalidadorCaches(IEnumerable<IServicioConCache> servicios)
    {
        this.servicios = servicios;
    }

    /// <summary>Vacía la caché de los servicios que guardan la entidad del aviso.</summary>
    public void Aplicar(CambioEntidadDto cambio)
    {
        foreach (var servicio in this.servicios)
        {
            if (servicio.EntidadesSincronizadas.Contains(cambio.Entidad))
            {
                servicio.LimpiarCache();
            }
        }
    }

    /// <summary>
    /// Vacía la caché de todos los servicios sincronizados. Se usa al recuperar la conexión, porque mientras estaba cortada se
    /// han podido perder avisos.
    /// </summary>
    public void InvalidarSincronizadas()
    {
        foreach (var servicio in this.servicios)
        {
            if (servicio.EntidadesSincronizadas.Count > 0)
            {
                servicio.LimpiarCache();
            }
        }
    }
}
