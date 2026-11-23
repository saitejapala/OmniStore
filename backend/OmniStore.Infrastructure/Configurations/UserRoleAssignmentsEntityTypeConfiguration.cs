using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OmniStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OmniStore.Infrastructure.Configurations
{
    internal class UserRoleAssignmentsEntityTypeConfiguration : IEntityTypeConfiguration<UserRoleAssignments>
    {
        public void Configure(EntityTypeBuilder<UserRoleAssignments> builder)
        {
            builder.ToTable("user_role_assignments");
            builder.HasKey(ura => new { ura.UserId, ura.RoleId });

            builder.HasOne(ura => ura.User)
                   .WithMany(u => u.UserRoleAssignments)
                   .HasForeignKey(ura => ura.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ura => ura.Role)
                   .WithMany(r => r.UserRoleAssignments)
                   .HasForeignKey(ura => ura.RoleId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
