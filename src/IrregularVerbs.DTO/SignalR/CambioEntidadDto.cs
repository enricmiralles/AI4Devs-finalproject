using IrregularVerbs.Shared;

namespace IrregularVerbs.DTO.SignalR
{
    /// <summary>
    /// Aviso de que una entidad ha cambiado en el servidor. Lo envía el servidor a los clientes conectados (salvo al que hizo el
    /// cambio) para que invaliden la caché de esa entidad (ver <see cref="ContratoSincronizacionCache"/>).
    /// </summary>
    public sealed class CambioEntidadDto
    {
        public EntidadSincronizada Entidad { get; set; }

        public long Id { get; set; }

        public TipoCambioEntidad Tipo { get; set; }
    }
}
