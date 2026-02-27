using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test4.Domain.Entities.Mapping
{
    public class OrderMap : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey("Id");
            builder.ToTable("Orders");

            builder.Property(o => o.Id).HasColumnName("Id");
            builder.Property(o => o.CustomerId).HasColumnName("CustomerId").IsRequired();
            builder.Property(o => o.OrderDate).HasColumnName("OrderDate").IsRequired();
            builder.Property(o => o.ImagePath).HasColumnName("ImagePath").HasDefaultValue("no-image");
        }
    }
}
