using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OmniStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OmniStore.Infrastructure.Configurations
{
    internal class DeliveryPartnerProfilesEntityTypeConfiguration : IEntityTypeConfiguration<DeliveryPartnerProfiles>
    {
        public void Configure(EntityTypeBuilder<DeliveryPartnerProfiles> builder)
        {
            builder.ToTable("delivery_partner_profiles");
            builder.HasKey(dp => dp.Id);
            builder.Property(u => u.Id)
            .HasIdentityOptions<long>(startValue: 1, incrementBy: 1);

            builder.Property(dp => dp.VehicleNumber)
                   .HasMaxLength(30)
                   .IsRequired();

            // Enforce 1:1 per user
            builder.HasIndex(dp => dp.UserId)
                   .IsUnique();

            builder.HasOne(dp => dp.User)
                   .WithOne(u => u.DeliveryPartnerProfile)
                   .HasForeignKey<DeliveryPartnerProfiles>(dp => dp.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
