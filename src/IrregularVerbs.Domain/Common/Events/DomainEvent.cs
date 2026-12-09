
namespace IrregularVerbs.Domain.Common.Events
{
    public abstract class DomainEvent 
    {
        /// <summary>
        /// Momento (UTC) en que se publica el evento. Lo informa quien lo publica (<c>DomainEventService</c>, con
        /// <c>TimeProvider</c>) mediante <see cref="MarcarFecha"/>: el dominio no lee el reloj.
        /// </summary>
        public DateTimeOffset DateOccurred { get; private set; }

        public void MarcarFecha(DateTimeOffset fecha) => DateOccurred = fecha;
    }
}
