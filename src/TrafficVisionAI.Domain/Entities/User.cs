using TrafficVisionAI.Domain.Common;

namespace TrafficVisionAI.Domain.Entities;

public class User : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public Guid RoleId { get; set; }

    public Role? Role { get; set; }


public DateTime? LastLoginAt { get; set; }

public bool IsEmailVerified { get; set; } = false;

public string? RefreshToken { get; set; }

public DateTime? RefreshTokenExpiryTime { get; set; }
}