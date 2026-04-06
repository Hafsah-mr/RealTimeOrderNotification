using Moq;
using RealTimeOrderNotification.Application.Features.Orders.Commands;
using RealTimeOrderNotification.Application.Interfaces;
using RealTimeOrderNotification.Domain.Entities;
using RealTimeOrderNotification.Domain.Enums;

namespace RealTimeOrderNotification.Tests.Application;

public class CreateOrderCommandHandlerTests
{
    private readonly Mock<IOrderRepository> _orderRepoMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();

    [Fact]
    public async Task Handle_ShouldCreateOrderAndReturnResponse()
    {
        var userId = Guid.NewGuid();
        var command = new CreateOrderCommand(userId, "Laptop", 999.99m);
        var handler = new CreateOrderCommandHandler(_orderRepoMock.Object, _unitOfWorkMock.Object);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(userId, result.UserId);
        Assert.Equal("Laptop", result.ProductName);
        Assert.Equal(999.99m, result.Amount);
        Assert.Equal(OrderStatus.Placed, result.Status);
    }

    [Fact]
    public async Task Handle_ShouldCallAddAsyncAndSaveChanges()
    {
        var command = new CreateOrderCommand(Guid.NewGuid(), "Laptop", 999.99m);
        var handler = new CreateOrderCommandHandler(_orderRepoMock.Object, _unitOfWorkMock.Object);

        await handler.Handle(command, CancellationToken.None);

        _orderRepoMock.Verify(
            r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()),
            Times.Once);
        _unitOfWorkMock.Verify(
            u => u.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
