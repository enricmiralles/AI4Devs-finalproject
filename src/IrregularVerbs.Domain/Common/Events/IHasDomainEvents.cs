

namespace IrregularVerbs.Domain.Common.Events
{
    public interface IHasDomainEvents
    {
        IReadOnlyList<DomainEvent> Events { get; }

        public void ClearEvents();

        public void AddDomainEvent(DomainEvent domainEvent);
    }
}
