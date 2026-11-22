namespace OmniStore.Domain.Entities;

public class RolePermissions
{
    public long RoleId { get; set; }
    public long PermissionId { get; set; }

    public Roles Role { get; set; } = null!;
    public Permissions Permission { get; set; } = null!;
}