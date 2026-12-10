namespace IrregularVerbs.Shared
{
    /// <summary>
    /// Entidades cuyos cambios el servidor avisa a los clientes conectados para que invaliden su caché (ver
    /// "Sincronización de la caché" en <c>docs/dev-standards/frontend.md</c> y ADR-T-0003). Una entidad se añade aquí solo si
    /// algún servicio del cliente la guarda en caché y su agregado lanza el evento de dominio de cambio. Hoy no hay ninguna; el
    /// ejemplo completo (<c>Clientes = 1</c>, con <c>ClienteCambiadoEvent</c>) está en la rama
    /// <c>Estructura-código-inicial---Carga-brownfield</c>.
    /// </summary>
    public enum EntidadSincronizada
    {
    }
}
