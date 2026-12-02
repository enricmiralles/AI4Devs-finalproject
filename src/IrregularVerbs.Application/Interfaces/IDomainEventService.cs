
using IrregularVerbs.Domain.Common.Events;


namespace IrregularVerbs.Application.Interfaces
{
    public interface IDomainEventService
    {
        Task Publish(DomainEvent domainEvent);

    }
}
