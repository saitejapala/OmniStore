namespace OmniStore.Domain.Entities;

public class UserRoleAssignments
{
    public long UserId { get; set; }
    public long RoleId { get; set; }
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    public Users User { get; set; } = null!;
    public Roles Role { get; set; } = null!;
}