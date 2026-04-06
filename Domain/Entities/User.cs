using RealTimeOrderNotification.Domain.Common;

namespace RealTimeOrderNotification.Domain.Entities;

/// <summary>
/// Represents a user/customer in the system.
/// Kept minimal — only fields needed for order and notification flows.
/// </summary>
public class User : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;

    private User() { } // EF Core constructor

    public static User Create(string name, string email)
    {
        return new User
        {
            Name = name,
            Email = email
        };
    }
}
