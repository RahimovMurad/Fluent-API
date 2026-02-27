using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test4.Domain.Abstraction;
using Test4.Domain.Entities;

namespace Test4.DataAccess
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly FluentContext _context;

        public CustomerRepository(FluentContext context)
        {
            _context = context;
        }

        public void AddData(Customer data)
        {
            _context.Customers.Add(data);
        }

        public void DeleteData(Customer data)
        {
            _context.Customers.Remove(data);
        }

        public IEnumerable<Customer> GetAll()
        {
            return _context.Customers;
        }

        public Customer? GetData(int id)
        {
            return _context.Customers.SingleOrDefault(c => c.Id == id);
        }

        public bool SaveChanges()
        {
            return _context.SaveChanges()>0;
        }

        public void UpdateData(Customer data)
        {
            _context.Customers.Update(data);
        }
    }
}
