using MassTransit;
using Microsoft.EntityFrameworkCore;
using RealTimeOrderNotification.Domain.Common;
using RealTimeOrderNotification.Domain.Entities;

namespace RealTimeOrderNotification.Infrastructure.Persistence;

/// <summary>
/// Application DbContext configured with MassTransit's Entity Framework Outbox.
/// 
/// The OutboxMessages table is managed by MassTransit and stores messages
/// that need to be published to RabbitMQ. These messages are written to the
/// database in the same transaction as domain entity changes, implementing
/// the Transactional Outbox Pattern.
/// </summary>
public class ApplicationDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Order> Orders => Set<Order>();

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure User entity
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(300);
        });

        // Configure Order entity
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ProductName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);

            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure MassTransit Outbox tables (OutboxMessage, OutboxState, InboxState)
        // These tables are used by MassTransit's Entity Framework Outbox to store
        // messages atomically with domain changes.
        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();
    }

    /// <summary>
    /// Extracts domain events from tracked entities.
    /// Called by the UnitOfWork before saving to dispatch events via MediatR.
    /// </summary>
    public IReadOnlyList<IDomainEvent> GetDomainEvents()
    {
        return ChangeTracker
            .Entries<BaseEntity>()
            .SelectMany(entry => entry.Entity.DomainEvents)
            .ToList()
            .AsReadOnly();
    }

    public void ClearDomainEvents()
    {
        ChangeTracker
            .Entries<BaseEntity>()
            .ToList()
            .ForEach(entry => entry.Entity.ClearDomainEvents());
    }
}
