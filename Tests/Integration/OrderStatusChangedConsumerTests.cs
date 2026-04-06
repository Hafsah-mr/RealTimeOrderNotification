using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using RealTimeOrderNotification.Application.Contracts;
using RealTimeOrderNotification.Application.Interfaces;
using RealTimeOrderNotification.Domain.Entities;
using RealTimeOrderNotification.Domain.Enums;
using RealTimeOrderNotification.Infrastructure.Messaging.Consumers;

namespace RealTimeOrderNotification.Tests.Integration;

/// <summary>
/// Integration test verifying the outbox-to-consumer flow:
/// Publishing an OrderStatusChangedMessage results in the consumer being triggered.
/// Uses MassTransit's in-memory test harness.
/// </summary>
public class OrderStatusChangedConsumerTests : IAsyncLifetime
{
    private ServiceProvider _provider = null!;
    private ITestHarness _harness = null!;

    public async Task InitializeAsync()
    {
        var services = new ServiceCollection();

        // Mock dependencies used by the consumer
        var notificationMock = new Mock<INotificationHubService>();
        var emailMock = new Mock<IEmailService>();
        var userRepoMock = new Mock<IUserRepository>();

        // Return a test user so the consumer can send notifications
        userRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(User.Create("Test User", "test@example.com"));

        services.AddSingleton(notificationMock);
        services.AddSingleton(notificationMock.Object);
        services.AddSingleton(emailMock);
        services.AddSingleton(emailMock.Object);
        services.AddSingleton(userRepoMock);
        services.AddSingleton(userRepoMock.Object);

        services.AddLogging();

        // Configure MassTransit in-memory test harness
        services.AddMassTransitTestHarness(cfg =>
        {
            cfg.AddConsumer<OrderStatusChangedConsumer>();
        });

        _provider = services.BuildServiceProvider(true);
        _harness = _provider.GetRequiredService<ITestHarness>();
        await _harness.Start();
    }

    public async Task DisposeAsync()
    {
        await _harness.Stop();
        await _provider.DisposeAsync();
    }

    [Fact]
    public async Task Consumer_ShouldBeTriggered_WhenOrderStatusChangedMessagePublished()
    {
        // Arrange
        var message = new OrderStatusChangedMessage
        {
            OrderId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            NewStatus = OrderStatus.Shipped,
            OccurredAt = DateTime.UtcNow
        };

        // Act — publish message to the in-memory bus
        await _harness.Bus.Publish(message);

        // Assert — verify the consumer consumed the message
        Assert.True(await _harness.Consumed.Any<OrderStatusChangedMessage>(),
            "The OrderStatusChangedMessage should have been consumed.");

        var consumerHarness = _harness.GetConsumerHarness<OrderStatusChangedConsumer>();
        Assert.True(await consumerHarness.Consumed.Any<OrderStatusChangedMessage>(),
            "The OrderStatusChangedConsumer should have consumed the message.");
    }

    [Fact]
    public async Task Consumer_ShouldSendSignalRAndEmail_WhenMessageConsumed()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();

        var notificationMock = _provider.GetRequiredService<Mock<INotificationHubService>>();
        var emailMock = _provider.GetRequiredService<Mock<IEmailService>>();

        var message = new OrderStatusChangedMessage
        {
            OrderId = orderId,
            UserId = userId,
            NewStatus = OrderStatus.Delivered,
            OccurredAt = DateTime.UtcNow
        };

        // Act
        await _harness.Bus.Publish(message);

        // Wait for consumer to finish
        Assert.True(await _harness.Consumed.Any<OrderStatusChangedMessage>());

        // Assert — verify both notification channels were called
        notificationMock.Verify(
            n => n.SendNotificationAsync(userId.ToString(), It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Once);

        emailMock.Verify(
            e => e.SendAsync("test@example.com", It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
