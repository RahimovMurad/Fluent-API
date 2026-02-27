using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test4.Domain.Abstraction
{
    public interface IRepository<T>
    {
        T? GetData(int id);
        IEnumerable<T> GetAll();
        void AddData(T data);
        void UpdateData(T data);
        void DeleteData(T data);
        bool SaveChanges();
    }
}
