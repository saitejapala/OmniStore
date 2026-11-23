using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OmniStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OmniStore.Infrastructure.Configurations
{
    internal class ShopsEntityTypeConfiguration : IEntityTypeConfiguration<Shops>
    {
        public void Configure(EntityTypeBuilder<Shops> builder)
        {
            builder.ToTable("shops");
            builder.HasKey(s => s.Id);
            builder.Property(u => u.Id)
           .HasIdentityOptions<long>(startValue: 1, incrementBy: 1);

            builder.Property(s => s.ShopName)
                   .HasMaxLength(200)
                   .IsRequired();

            builder.Property(s => s.GstNumber)
                   .HasMaxLength(30);

            builder.Property(s => s.Address)
                   .HasMaxLength(400);

            builder.HasIndex(s => s.OwnerUserId);

            builder.HasOne(s => s.OwnerUser)
                   .WithMany(u => u.OwnedShops)
                   .HasForeignKey(s => s.OwnerUserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
