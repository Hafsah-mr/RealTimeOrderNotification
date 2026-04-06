namespace RealTimeOrderNotification.Application.Interfaces;

/// <summary>
/// Unit of Work abstraction that ensures domain events are dispatched
/// and persisted to the outbox within the same database transaction.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
