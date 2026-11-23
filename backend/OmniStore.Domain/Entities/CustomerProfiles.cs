using System;
using System.Collections.Generic;
using System.Text;

namespace OmniStore.Domain.Entities
{
    public class CustomerProfiles
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string? DefaultAddress { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Users User { get; set; } = null!;
    }
}
