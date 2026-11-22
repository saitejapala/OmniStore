namespace OmniStore.Domain.Entities;

public class Permissions
{
    public long Id { get; set; }
    public string Code { get; set; } = string.Empty; // Resource.Action
    public string? Description { get; set; }

    public ICollection<RolePermissions> RolePermissions { get; set; } = new List<RolePermissions>();
}