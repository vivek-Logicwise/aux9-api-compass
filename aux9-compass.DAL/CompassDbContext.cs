using aux9_compass.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace aux9_compass.DAL
{
    public sealed class CompassDbContext : DbContext
    {
        public CompassDbContext(DbContextOptions<CompassDbContext> options) : base(options)
        {
        }

        public DbSet<CompassItem> CompassItems => Set<CompassItem>();
        public DbSet<AuthorizationEntry> AuthorizationEntries => Set<AuthorizationEntry>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CompassItem>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
                entity.Property(x => x.Category).HasMaxLength(100).IsRequired();
                entity.Property(x => x.CreatedUtc).IsRequired();
            });

            modelBuilder.Entity<AuthorizationEntry>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Email).HasMaxLength(320).IsRequired();
                entity.Property(x => x.App).HasMaxLength(100).IsRequired();
                entity.Property(x => x.IsActive).IsRequired();
                entity.Property(x => x.CreatedUtc).IsRequired();
                entity.HasIndex(x => new { x.Email, x.App }).IsUnique();
            });
        }
    }
}
