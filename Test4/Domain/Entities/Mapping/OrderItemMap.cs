using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test4.Domain.Entities;

namespace Test4.Domain.Entities.Mapping
{
    public class OrderItemMap : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItems");

            builder.HasKey(x => x.Id);

            builder.Property(oi => oi.Id).HasColumnName("Id");
            builder.Property(oi => oi.Quantity).HasColumnName("Quantity").IsRequired();
            builder.Property(oi => oi.UnitPrice).HasColumnName("UnitPrice").IsRequired().HasPrecision(18, 2);
            builder.Property(oi => oi.OrderId).HasColumnName("OrderId").IsRequired();

            builder.HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
