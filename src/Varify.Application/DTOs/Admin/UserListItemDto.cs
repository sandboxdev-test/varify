namespace Varify.Application.DTOs.Admin;

public class UserListItemDto
{
    public string Id { get; set; } = null!;

    public string DisplayName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Role { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public bool IsBanned { get; set; }

    public bool IsZinkMember { get; set; }
}
