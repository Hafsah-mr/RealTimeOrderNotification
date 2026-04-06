using MediatR;
using RealTimeOrderNotification.Application.DTOs;
using RealTimeOrderNotification.Application.Interfaces;

namespace RealTimeOrderNotification.Application.Features.Orders.Queries;

public class GetAllOrdersQueryHandler : IRequestHandler<GetAllOrdersQuery, IReadOnlyList<OrderResponse>>
{
    private readonly IOrderRepository _orderRepository;

    public GetAllOrdersQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<IReadOnlyList<OrderResponse>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _orderRepository.GetAllAsync(cancellationToken);

        return orders.Select(o => new OrderResponse(
            o.Id, o.UserId, o.ProductName,
            o.Amount, o.Status, o.CreatedAt, o.UpdatedAt))
            .ToList()
            .AsReadOnly();
    }
}
