using Microsoft.EntityFrameworkCore;

using Test4.Domain.Entities;
using Test4.Domain.Entities.Mapping;

namespace Test4.DataAccess
{
    public class FluentContext : DbContext
    {
        public DbSet<Order> Orders { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {   
            optionsBuilder
                .UseSqlServer("Data Source=(localdb)\\ProjectModels;Initial Catalog=StepFluentDb;Integrated Security=True;Trust Server Certificate=False;")
                .UseLazyLoadingProxies();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new CustomerMap());
            modelBuilder.ApplyConfiguration(new OrderMap());
            modelBuilder.ApplyConfiguration(new OrderItemMap());
        }
    }
}
