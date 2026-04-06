using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RealTimeOrderNotification.Application.Interfaces;
using RealTimeOrderNotification.Infrastructure.Email;
using RealTimeOrderNotification.Infrastructure.Messaging.Consumers;
using RealTimeOrderNotification.Infrastructure.Notifications;
using RealTimeOrderNotification.Infrastructure.Persistence;
using RealTimeOrderNotification.Infrastructure.Persistence.Repositories;

namespace RealTimeOrderNotification.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ?? Database ??
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sqlOptions => sqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        // ?? Repositories ??
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // ?? MassTransit + RabbitMQ + Entity Framework Outbox ??
        services.AddMassTransit(busConfig =>
        {
            // Register consumers
            busConfig.AddConsumer<OrderStatusChangedConsumer>();

            // Configure MassTransit's Entity Framework Outbox.
            // This intercepts IPublishEndpoint.Publish() calls and writes messages
            // to the OutboxMessages table instead of directly to RabbitMQ.
            // A background delivery service then publishes them to the broker.
            busConfig.AddEntityFrameworkOutbox<ApplicationDbContext>(outboxConfig =>
            {
                // How often the delivery service checks for pending outbox messages
                outboxConfig.QueryDelay = TimeSpan.FromSeconds(5);

                // Use SQL Server for outbox storage
                outboxConfig.UseSqlServer();

                // Enable the background delivery service that reads from OutboxMessages
                // and publishes to RabbitMQ
                outboxConfig.UseBusOutbox();
            });

            busConfig.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(configuration["RabbitMQ:Host"] ?? "localhost", "/", h =>
                {
                    h.Username(configuration["RabbitMQ:Username"] ?? "guest");
                    h.Password(configuration["RabbitMQ:Password"] ?? "guest");
                });

                // Configure the consumer endpoint with concurrency settings
                // for horizontal scaling and high throughput
                cfg.ReceiveEndpoint("order-status-changed", endpoint =>
                {
                    // Number of messages pre-fetched from RabbitMQ
                    endpoint.PrefetchCount = 16;

                    // Maximum concurrent messages processed by this consumer instance
                    endpoint.ConcurrentMessageLimit = 8;

                    endpoint.ConfigureConsumer<OrderStatusChangedConsumer>(context);
                });
            });
        });

        // ?? SignalR ??
        services.AddSignalR();
        services.AddScoped<INotificationHubService, SignalRNotificationService>();

        // ?? Email Service ??
        // Use MockEmailService for development; switch to SendGridEmailService for production
        services.AddScoped<IEmailService, MockEmailService>();

        return services;
    }
}
