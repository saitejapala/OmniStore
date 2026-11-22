
namespace OmniStore.Domain.Entities;

public class Shops
{
    public long Id { get; set; }
    public long OwnerUserId { get; set; }
    public string ShopName { get; set; } = string.Empty;
    public string? GstNumber { get; set; }
    public string? Address { get; set; }
    public bool IsApproved { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Users OwnerUser { get; set; } = null!;
}