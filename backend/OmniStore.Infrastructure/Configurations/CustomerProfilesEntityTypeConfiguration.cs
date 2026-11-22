using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OmniStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace OmniStore.Infrastructure.Configurations
{
    internal class CustomerProfilesEntityTypeConfiguration : IEntityTypeConfiguration<CustomerProfiles>
    {
        public void Configure(EntityTypeBuilder<CustomerProfiles> builder)
        {
            builder.ToTable("customer_profiles");
            builder.HasKey(cp => cp.Id);
            builder.Property(u => u.Id)
            .HasIdentityOptions<long>(startValue: 1, incrementBy: 1);

            builder.Property(cp => cp.DefaultAddress)
                   .HasMaxLength(400);

            // Enforce 1:1 per user
            builder.HasIndex(cp => cp.UserId)
                   .IsUnique();

            builder.HasOne(cp => cp.User)
                   .WithOne(u => u.CustomerProfile)
                   .HasForeignKey<CustomerProfiles>(cp => cp.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
