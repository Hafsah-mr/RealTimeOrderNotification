using RealTimeOrderNotification.Domain.Enums;

namespace RealTimeOrderNotification.Application.DTOs;

public record CreateOrderRequest(Guid UserId, string ProductName, decimal Amount);

public record UpdateOrderStatusRequest(OrderStatus NewStatus);

public record OrderResponse(
    Guid Id,
    Guid UserId,
    string ProductName,
    decimal Amount,
    OrderStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
