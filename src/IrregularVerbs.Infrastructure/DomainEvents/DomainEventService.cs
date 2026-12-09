using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Domain.Common.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace IrregularVerbs.Infrastructure.DomainEvents
{
    public class DomainEventService : IDomainEventService
    {
        private readonly ILogger<DomainEventService> _logger;
        private readonly IPublisher _mediator;
        private readonly TimeProvider _timeProvider;

        public DomainEventService(ILogger<DomainEventService> logger, IPublisher mediator, TimeProvider timeProvider)
        {
            _logger = logger;
            _mediator = mediator;
            _timeProvider = timeProvider;
        }

        public async Task Publish(DomainEvent domainEvent)
        {
            domainEvent.MarcarFecha(_timeProvider.GetUtcNow());
            _logger.LogInformation("Publishing domain event. Event - {event}", domainEvent.GetType().Name);
            await _mediator.Publish(GetNotificationCorrespondingToDomainEvent(domainEvent));
        }

        private INotification GetNotificationCorrespondingToDomainEvent(DomainEvent domainEvent)
        {
            return (INotification)Activator.CreateInstance(
                typeof(DomainEventNotification<>).MakeGenericType(domainEvent.GetType()), domainEvent);
        }
    }
}
