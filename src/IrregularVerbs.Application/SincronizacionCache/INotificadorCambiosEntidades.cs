using IrregularVerbs.DTO.SignalR;

namespace IrregularVerbs.Application.SincronizacionCache
{
    /// <summary>
    /// Avisa a los clientes conectados de que una entidad ha cambiado, para que invaliden su caché (ADR-T-0002). Lo implementa
    /// <c>Infrastructure</c> (SignalR para WebAssembly y un canal en memoria para los circuitos de Server). No se llama
    /// directamente: el handler del evento de dominio de cambio lo encola con <c>IAccionesPostCommit</c>, para que solo se
    /// avise si la transacción se confirma.
    /// </summary>
    public interface INotificadorCambiosEntidades
    {
        /// <summary>
        /// Envía el aviso a todas las conexiones salvo a la que hizo la petición en curso (cabecera
        /// <see cref="ContratoSincronizacionCache.CabeceraConexion"/>). Un fallo de envío no se propaga.
        /// </summary>
        Task NotificarAsync(CambioEntidadDto cambio, CancellationToken cancellationToken);
    }
}
