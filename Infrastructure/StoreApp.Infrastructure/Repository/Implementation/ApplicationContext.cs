using Microsoft.EntityFrameworkCore;

namespace StoreApp.Infrastructure.Repository.Implementation
{
    public sealed class ApplicationContext : DbContext
    {
        public DbSet<Domain.Brand> Brands { get; set; }
 
        public ApplicationContext()
        {
        }

        public ApplicationContext(DbContextOptions<ApplicationContext> options)
            : base(options)
        {
            if (this.Database.ProviderName != "Microsoft.EntityFrameworkCore.InMemory")
                Database.Migrate();
        }
    }
}