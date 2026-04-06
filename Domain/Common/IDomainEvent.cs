using MediatR;

namespace RealTimeOrderNotification.Domain.Common;

/// <summary>
/// Marker interface for domain events.
/// Domain events are raised within the domain layer and handled in the application layer.
/// They represent something meaningful that happened in the domain.
/// </summary>
public interface IDomainEvent : INotification
{
}
