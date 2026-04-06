using MediatR;
using RealTimeOrderNotification.Application.DTOs;

namespace RealTimeOrderNotification.Application.Features.Orders.Queries;

public record GetAllOrdersQuery : IRequest<IReadOnlyList<OrderResponse>>;
