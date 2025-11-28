using Microsoft.EntityFrameworkCore;
using Concessionaria.Domain.Entities;

namespace Concessionaria.Infrastructure.Data
{
    public class ConcessionariaDbContext : DbContext
    {
        public ConcessionariaDbContext(DbContextOptions<ConcessionariaDbContext> options) : base(options) { }

        public DbSet<Vehicle> Vehicles { get; set; } = null!;
        public DbSet<Brand> Brands { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Brand>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.Name).IsRequired().HasMaxLength(100);
                b.HasMany(x => x.Vehicles)
                 .WithOne(v => v.Brand)
                 .HasForeignKey(v => v.BrandId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Vehicle>(v =>
            {
                v.HasKey(x => x.Id);
                v.Property(x => x.Model).IsRequired().HasMaxLength(150);
                v.Property(x => x.Price).HasColumnType("decimal(18,2)");
                v.Property(x => x.Year).IsRequired();
            });

            modelBuilder.Entity<Brand>().HasData(
                new Brand { Id = 1, Name = "Toyota" },
                new Brand { Id = 2, Name = "Ford" }
            );
        }
    }
}
