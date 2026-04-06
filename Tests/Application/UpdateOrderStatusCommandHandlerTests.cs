using Moq;
using RealTimeOrderNotification.Application.Features.Orders.Commands;
using RealTimeOrderNotification.Application.Interfaces;
using RealTimeOrderNotification.Domain.Entities;
using RealTimeOrderNotification.Domain.Enums;

namespace RealTimeOrderNotification.Tests.Application;

public class UpdateOrderStatusCommandHandlerTests
{
    private readonly Mock<IOrderRepository> _orderRepoMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();

    [Fact]
    public async Task Handle_ValidTransition_ShouldUpdateStatusAndReturnResponse()
    {
        var userId = Guid.NewGuid();
        var order = Order.Create(userId, "Laptop", 999.99m);
        _orderRepoMock
            .Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var command = new UpdateOrderStatusCommand(order.Id, OrderStatus.Shipped);
        var handler = new UpdateOrderStatusCommandHandler(_orderRepoMock.Object, _unitOfWorkMock.Object);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.Equal(OrderStatus.Shipped, result.Status);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_OrderNotFound_ShouldThrowKeyNotFoundException()
    {
        _orderRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        var command = new UpdateOrderStatusCommand(Guid.NewGuid(), OrderStatus.Shipped);
        var handler = new UpdateOrderStatusCommandHandler(_orderRepoMock.Object, _unitOfWorkMock.Object);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_InvalidTransition_ShouldThrowInvalidOperationException()
    {
        var order = Order.Create(Guid.NewGuid(), "Laptop", 999.99m);
        _orderRepoMock
            .Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        // Placed ? Delivered is invalid
        var command = new UpdateOrderStatusCommand(order.Id, OrderStatus.Delivered);
        var handler = new UpdateOrderStatusCommandHandler(_orderRepoMock.Object, _unitOfWorkMock.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.Handle(command, CancellationToken.None));
    }
}
