using MediatR;
using RealTimeOrderNotification.Application.DTOs;

namespace RealTimeOrderNotification.Application.Features.Orders.Queries;

public record GetOrderByIdQuery(Guid OrderId) : IRequest<OrderResponse?>;
