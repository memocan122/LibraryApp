using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories.@interface
{
    public interface IRepository<T>
    {
        void create(T data);
        void update(int id, T data);
        void delete(int id);
        T Get(Predicate<T>? predicate);
        List<T> GetAll(Predicate<T>? predicate);
    }
}

