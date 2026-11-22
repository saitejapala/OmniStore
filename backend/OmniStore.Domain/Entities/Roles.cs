namespace OmniStore.Domain.Entities;

public class Roles
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<UserRoleAssignments> UserRoleAssignments { get; set; } = new List<UserRoleAssignments>();
    public ICollection<RolePermissions> RolePermissions { get; set; } = new List<RolePermissions>();
}