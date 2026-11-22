using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OmniStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace OmniStore.Infrastructure.Configurations
{
    internal class RolesEntityTypeConfiguration : IEntityTypeConfiguration<Roles>
    {
        public void Configure(EntityTypeBuilder<Roles> builder)
        {
            builder.ToTable("roles");
            builder.HasKey(r => r.Id);
            builder.Property(u => u.Id)
           .HasIdentityOptions<long>(startValue: 1, incrementBy: 1);

            builder.Property(r => r.Name)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(r => r.Description)
                   .HasMaxLength(255);

            builder.HasIndex(r => r.Name)
                   .IsUnique();
        }
    }
}
