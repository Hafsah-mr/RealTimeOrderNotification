using MediatR;
using RealTimeOrderNotification.Application.DTOs;
using RealTimeOrderNotification.Application.Interfaces;

namespace RealTimeOrderNotification.Application.Features.Orders.Commands;

public class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand, OrderResponse>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateOrderStatusCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<OrderResponse> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Order {request.OrderId} not found.");

        // Domain logic validates the transition and raises the domain event
        order.UpdateStatus(request.NewStatus);

        // SaveChangesAsync dispatches domain events AND writes outbox messages
        // atomically in the same database transaction.
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new OrderResponse(
            order.Id, order.UserId, order.ProductName,
            order.Amount, order.Status, order.CreatedAt, order.UpdatedAt);
    }
}
