using MediatR;
using RealTimeOrderNotification.Application.Interfaces;

namespace RealTimeOrderNotification.Infrastructure.Persistence;

/// <summary>
/// Unit of Work implementation that:
/// 1. Extracts domain events from tracked entities
/// 2. Dispatches them via MediatR (which writes outbox messages via the domain event handler)
/// 3. Saves everything in a single database transaction
/// 
/// This ensures that order status changes AND outbox messages are committed atomically,
/// preventing the "dual-write" problem.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IMediator _mediator;

    public UnitOfWork(ApplicationDbContext dbContext, IMediator mediator)
    {
        _dbContext = dbContext;
        _mediator = mediator;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Extract domain events before saving
        var domainEvents = _dbContext.GetDomainEvents();

        // Clear events from entities to prevent re-dispatch
        _dbContext.ClearDomainEvents();

        // Dispatch domain events via MediatR.
        // The OrderStatusChangedDomainEventHandler publishes to MassTransit,
        // which (via the EF outbox) writes to the OutboxMessages table.
        foreach (var domainEvent in domainEvents)
        {
            await _mediator.Publish(domainEvent, cancellationToken);
        }

        // Save entity changes AND outbox messages in a single transaction.
        // This is the core of the Outbox Pattern — atomicity between
        // business data and messaging data.
        return await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
