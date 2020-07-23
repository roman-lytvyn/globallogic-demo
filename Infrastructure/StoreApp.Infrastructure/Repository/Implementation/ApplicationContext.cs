using Microsoft.EntityFrameworkCore;
using StoreApp.Domain;

namespace StoreApp.Infrastructure.Repository.Implementation
{
    public sealed partial class ApplicationContext : DbContext
    {
        public DbSet<Brand> Brands { get; set; }
 
        public ApplicationContext()
        {
        }

        public ApplicationContext(DbContextOptions<ApplicationContext> options)
            : base(options)
        {
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Brand>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired();
            });

            modelBuilder.Entity<BrandQuantity>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Quantity).IsRequired();
                entity.Property(e => e.TimeReceived).IsRequired();
                entity.HasOne(d => d.Brand)
                    .WithMany(p => p.QuantityHistory);
            });
            
            OnModelCreatingPartial(modelBuilder);
        }
        
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}