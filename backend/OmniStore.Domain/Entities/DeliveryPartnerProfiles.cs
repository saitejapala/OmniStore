using System;
using System.Collections.Generic;
using System.Text;

namespace OmniStore.Domain.Entities
{
    public class DeliveryPartnerProfiles
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string VehicleNumber { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Users User { get; set; } = null!;
    }
}
