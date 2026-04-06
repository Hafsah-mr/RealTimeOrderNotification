using MediatR;
using RealTimeOrderNotification.Application.DTOs;
using RealTimeOrderNotification.Application.Interfaces;
using RealTimeOrderNotification.Domain.Entities;

namespace RealTimeOrderNotification.Application.Features.Orders.Commands;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderResponse>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<OrderResponse> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = Order.Create(request.UserId, request.ProductName, request.Amount);

        await _orderRepository.AddAsync(order, cancellationToken);

        // SaveChangesAsync dispatches domain events AND persists outbox messages
        // in the same transaction — this is the Outbox Pattern in action.
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new OrderResponse(
            order.Id, order.UserId, order.ProductName,
            order.Amount, order.Status, order.CreatedAt, order.UpdatedAt);
    }
}
