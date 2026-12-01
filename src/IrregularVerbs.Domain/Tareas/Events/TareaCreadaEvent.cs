using IrregularVerbs.Domain.Common.Events;

namespace IrregularVerbs.Domain.Tareas.Events
{
    /// <summary>
    /// Se ha dado de alta una tarea. Lo atiende el agregado Cliente (un cliente potencial con una tarea pasa a activo).
    /// </summary>
    public class TareaCreadaEvent : DomainEvent
    {
        public TareaCreadaEvent(long idCliente)
        {
            this.IdCliente = idCliente;
        }

        public long IdCliente { get; }
    }
}
