using MediatR;
using RealTimeOrderNotification.Application.DTOs;
using RealTimeOrderNotification.Domain.Enums;

namespace RealTimeOrderNotification.Application.Features.Orders.Commands;

public record UpdateOrderStatusCommand(Guid OrderId, OrderStatus NewStatus)
    : IRequest<OrderResponse>;
