using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test4.Domain.Entities;

namespace Test4.Domain.Abstraction
{
    public interface IOrderRepository:IRepository<Order>
    {
    }
}
