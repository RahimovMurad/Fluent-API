using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test4.Domain.Abstraction;

namespace Test4.DataAccess
{
    public class EfUnitOfWork : IUnitOfWork
    {
        private FluentContext _context = new FluentContext();
        public ICustomerRepository CustomerRepository => new CustomerRepository(_context);

        public IOrderRepository OrderRepository => new OrderRepository(_context);
    }
}
