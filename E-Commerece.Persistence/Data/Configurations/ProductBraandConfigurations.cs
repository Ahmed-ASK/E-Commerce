using E_Commerce.Domain.Entities.Base.ProductModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerece.Persistence.Data.Configurations
{
    public class ProductBraandConfigurations : IEntityTypeConfiguration<ProductBrand>
    {
        public void Configure(EntityTypeBuilder<ProductBrand> builder)
        {
            builder.Property(X => X.Name).HasMaxLength(100);
        }
    }
}
