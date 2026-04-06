using MediatR;
using RealTimeOrderNotification.Application.DTOs;
using RealTimeOrderNotification.Application.Interfaces;

namespace RealTimeOrderNotification.Application.Features.Orders.Queries;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderResponse?>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrderByIdQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<OrderResponse?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
        if (order is null) return null;

        return new OrderResponse(
            order.Id, order.UserId, order.ProductName,
            order.Amount, order.Status, order.CreatedAt, order.UpdatedAt);
    }
}
