using Microsoft.EntityFrameworkCore;
using ProviderAssignmentStarter.Models;

namespace ProviderAssignmentStarter.Data
{
    public class ProviderContext : DbContext
    {
        public ProviderContext(DbContextOptions<ProviderContext> options) : base(options)
        {
        }

        public DbSet<Provider> Providers { get; set; } = null!;
        public DbSet<License> Licenses { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Provider entity
            modelBuilder.Entity<Provider>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
                entity.Property(e => e.ProviderType).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
                entity.Property(e => e.ContactEmail).HasMaxLength(255);
                entity.Property(e => e.ContactPhone).HasMaxLength(20);
                entity.Property(e => e.Address).HasMaxLength(500);
                entity.Property(e => e.County).HasMaxLength(100);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
                
                // Global query filter for soft delete on Providers
                entity.HasQueryFilter(p => !p.IsDeleted);

                // One-to-many relationship
                entity.HasMany(p => p.Licenses)
                    .WithOne(l => l.Provider)
                    .HasForeignKey(l => l.ProviderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure License entity
            modelBuilder.Entity<License>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.LicenseType).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LicenseNumber).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
                
                // Global query filter for soft delete on Licenses
                entity.HasQueryFilter(l => !l.IsDeleted);

                // Foreign key relationship
                entity.HasOne(l => l.Provider)
                    .WithMany(p => p.Licenses)
                    .HasForeignKey(l => l.ProviderId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Index for better query performance
                entity.HasIndex(e => e.ProviderId);
            });
        }
    }
}
