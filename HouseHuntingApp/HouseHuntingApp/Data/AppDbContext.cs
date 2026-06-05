using Microsoft.EntityFrameworkCore;
using HouseHuntingApp.Models;

namespace HouseHuntingApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Property> Properties { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<UnitImage> UnitImages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Cascade delete: If a unit is deleted, delete its associated image records too
            modelBuilder.Entity<Unit>()
                .HasMany(u => u.Images)
                .WithOne(i => i.Unit)
                .HasForeignKey(i => i.UnitId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}