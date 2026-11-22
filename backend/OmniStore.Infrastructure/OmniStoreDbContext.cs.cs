using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using OmniStore.Domain.Entities;
using OmniStore.Infrastructure.Configurations;

namespace OmniStore.Infrastructure
{
    public class OmniStoreDbContext : DbContext
    {
        public OmniStoreDbContext(DbContextOptions<OmniStoreDbContext> options)
        : base(options)
        {
        }
        public DbSet<Users> Users { get; set; } = null!;
        public DbSet<UserRoleAssignments> UserRoleAssignments { get; set; } = null!;
        public DbSet<Shops> Shops { get; set; } = null!;
        public DbSet<CustomerProfiles> CustomerProfiles { get; set; } = null!;
        public DbSet<DeliveryPartnerProfiles> DeliveryPartnerProfiles { get; set; } = null!;
        public DbSet<Permissions> Permissions { get; set; } = null!;
        public DbSet<Roles> Roles { get; set; } = null!;
        public DbSet<RolePermissions> RolePermissions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UsersEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new UserRoleAssignmentsEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new ShopsEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new CustomerProfilesEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new DeliveryPartnerProfilesEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new PermissionsEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new RolesEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new RolePermissionsEntityTypeConfiguration());
        }
    }
}
