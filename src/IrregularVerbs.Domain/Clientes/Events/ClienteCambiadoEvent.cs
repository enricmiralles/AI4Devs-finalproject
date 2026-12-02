using IrregularVerbs.Domain.Common.Events;
using IrregularVerbs.Shared;

namespace IrregularVerbs.Domain.Clientes.Events
{
    /// <summary>
    /// Un cliente se ha dado de alta, se ha modificado o se va a borrar. Lo atiende la capa de aplicación para avisar a los
    /// clientes conectados de que invaliden su caché de clientes (ver ADR-T-0002).
    /// </summary>
    public class ClienteCambiadoEvent : DomainEvent
    {
        private readonly Cliente cliente;

        public ClienteCambiadoEvent(Cliente cliente, TipoCambioEntidad tipo)
        {
            this.cliente = cliente;
            this.Tipo = tipo;
        }

        /// <summary>
        /// Id del cliente. Se lee del agregado al tratar el evento: en un alta el id no existe hasta guardar, y el evento se
        /// publica después de <c>SaveChanges</c>.
        /// </summary>
        public long IdCliente => this.cliente.Id;

        public TipoCambioEntidad Tipo { get; }
    }
}
