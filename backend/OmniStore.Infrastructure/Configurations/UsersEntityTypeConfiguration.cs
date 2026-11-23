using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OmniStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OmniStore.Infrastructure.Configurations 
{
    internal class UsersEntityTypeConfiguration : IEntityTypeConfiguration<Users>
    {
        public void Configure(EntityTypeBuilder<Users> builder)
        {
            builder.ToTable("users");
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Id)
                   .HasIdentityOptions<long>(startValue: 1, incrementBy: 1);

            builder.Property(u => u.FullName)
                   .HasMaxLength(150)
                   .IsRequired();

            builder.Property(u => u.Email)
                   .HasMaxLength(255);

            builder.Property(u => u.Phone)
                   .HasMaxLength(20);

            builder.Property(u => u.PasswordHash)
                   .IsRequired();

            // Filtered unique indexes in PostgreSQL allow multiple NULLs while preventing duplicates
            builder.HasIndex(u => u.Email)
                   .IsUnique()
                   .HasFilter("\"Email\" IS NOT NULL");

            builder.HasIndex(u => u.Phone)
                   .IsUnique()
                   .HasFilter("\"Phone\" IS NOT NULL");
        }
    }
}
