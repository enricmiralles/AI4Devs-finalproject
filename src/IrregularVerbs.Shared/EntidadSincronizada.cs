namespace IrregularVerbs.Shared
{
    /// <summary>
    /// Entidades cuyos cambios el servidor avisa a los clientes conectados para que invaliden su caché (ver
    /// "Sincronización de la caché" en <c>docs/dev-standards/frontend.md</c> y ADR-T-0002). Una entidad se añade aquí solo si
    /// algún servicio del cliente la guarda en caché y su agregado lanza el evento de dominio de cambio.
    /// </summary>
    public enum EntidadSincronizada
    {
        Clientes = 1,
    }
}
