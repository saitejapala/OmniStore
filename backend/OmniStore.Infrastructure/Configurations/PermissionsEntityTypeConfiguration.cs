using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OmniStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OmniStore.Infrastructure.Configurations
{
    internal class PermissionsEntityTypeConfiguration : IEntityTypeConfiguration<Permissions>
    {
        public void Configure(EntityTypeBuilder<Permissions> builder)
        {
            builder.ToTable("permissions");
            builder.HasKey(p => p.Id);
            builder.Property(u => u.Id)
            .HasIdentityOptions<long>(startValue: 1, incrementBy: 1);

            builder.Property(p => p.Code)
                   .HasMaxLength(120)
                   .IsRequired();

            builder.Property(p => p.Description)
                   .HasMaxLength(255);

            builder.HasIndex(p => p.Code)
                   .IsUnique();
        }
    }
}
