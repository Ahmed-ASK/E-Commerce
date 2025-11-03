using E_Commerce.Domain.Entities.Base.ProductModule;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace E_Commerece.Persistence.Data.DbContexts
{
    public class StoreDbContext : DbContext
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductBrand> ProductBrnds { get; set; }
        public DbSet<ProductType> ProductType { get; set; }
    }
}
