using MediatR;
using RealTimeOrderNotification.Application.DTOs;

namespace RealTimeOrderNotification.Application.Features.Orders.Commands;

public record CreateOrderCommand(Guid UserId, string ProductName, decimal Amount)
    : IRequest<OrderResponse>;
