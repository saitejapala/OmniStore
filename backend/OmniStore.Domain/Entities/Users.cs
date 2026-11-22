using System;
using System.Collections.Generic;
using System.Text;

namespace OmniStore.Domain.Entities
{
    public class Users
    {
        public long Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string PasswordHash { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<UserRoleAssignments> UserRoleAssignments { get; set; } = new List<UserRoleAssignments>();
        public ICollection<Shops> OwnedShops { get; set; } = new List<Shops>();
        public CustomerProfiles? CustomerProfile { get; set; }
        public DeliveryPartnerProfiles? DeliveryPartnerProfile { get; set; }
    }
}
