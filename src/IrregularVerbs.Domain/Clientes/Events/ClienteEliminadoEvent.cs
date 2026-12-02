using IrregularVerbs.Domain.Common.Events;

namespace IrregularVerbs.Domain.Clientes.Events
{
    /// <summary>
    /// Se va a borrar un cliente. Lo atiende el agregado Tarea, que rechaza el borrado si el cliente tiene tareas.
    /// </summary>
    public class ClienteEliminadoEvent : DomainEvent
    {
        public ClienteEliminadoEvent(long idCliente)
        {
            this.IdCliente = idCliente;
        }

        public long IdCliente { get; }
    }
}
