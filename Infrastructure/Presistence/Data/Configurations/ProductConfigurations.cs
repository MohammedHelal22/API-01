using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data.Configurations
{
    class ProductConfigurations : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(e => e.Price).HasColumnType("decimal(18,3)");
            builder.HasOne(e => e.ProductBrand)
                .WithMany().HasForeignKey(e => e.BrandId);
            builder.HasOne(e => e.ProductType)
                .WithMany()
                .HasForeignKey(e => e.TypeId);
        }
    }
}
