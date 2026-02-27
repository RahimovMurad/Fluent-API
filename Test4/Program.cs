using Test4.DataAccess;
using Test4.Domain.Abstraction;
using Test4.Domain.Entities;

namespace Test4
{
    public  class Program
    {
        static IUnitOfWork context = new EfUnitOfWork();
        static void Main(string[] args)
        {
            var c1 = new Customer
            {
                City = "Baku",
                CompanyName = "Step IT Academy",
                ContactName = "+9942111111"
            };

            var c2 = new Customer
            {
                City = "Gence",
                CompanyName = "Elvin Academy",
                ContactName = "+9942222222"
            };

            context.CustomerRepository.AddData(c1);
            context.CustomerRepository.AddData(c2);
            context.CustomerRepository.SaveChanges();

            var order1 = new Order
            {
                OrderDate = DateTime.Now,
                ImagePath = "order1.jpg",
                CustomerId = c1.Id
            };

            var orderItem1 = new OrderItem
            {
                Quantity = 2,
                UnitPrice = 15.50m,
                OrderId = order1.Id
            };

            var orderItem2 = new OrderItem
            {
                Quantity = 1,
                UnitPrice = 25.00m,
                OrderId = order1.Id
            };

            order1.OrderItems.Add(orderItem1);
            order1.OrderItems.Add(orderItem2);

            context.OrderRepository.AddData(order1);
            context.OrderRepository.SaveChanges();

            Console.WriteLine("=== CUSTOMERS ===");
            var customers = context.CustomerRepository.GetAll();
            foreach (var c in customers)
            {
                Console.WriteLine($"{c.Id}. {c.City} | {c.CompanyName} | {c.ContactName}");
            }

            Console.WriteLine("\n=== ORDERS ===");
            var orders = context.OrderRepository.GetAll();
            foreach (var order in orders)
            {
                Console.WriteLine($"Order {order.Id}: {order.OrderDate:yyyy-MM-dd} | Customer: {order.Customer?.CompanyName}");
                foreach (var item in order.OrderItems)
                {
                    Console.WriteLine($"  - Item: {item.Quantity} x {item.UnitPrice:C} = {item.TotalPrice:C}");
                }
                Console.WriteLine();
            }
        }
    }
}
