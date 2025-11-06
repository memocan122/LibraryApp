using Domain.Comon;
using Repository.Repositories.@interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories.impilimentations
{
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        public void create(T data)
        {
            try
            {
                {
                    if (data is null) { throw new ArgumentNullException(nameof(data), "Data cannot be null"); }

                    AppDbContext<T>.Datas.Add(data);
                }
            }
            catch (Exception.ex)
            {
                throw;
                Console.WriteLine("Data is null");
            }

        public void delete(int id)
        {
            throw new NotImplementedException();
        }

        public T Get(Predicate<T>? predicate)
        {
            throw new NotImplementedException();
        }

        public List<T> GetAll(Predicate<T>? predicate)
        {
            throw new NotImplementedException();
        }

        public void update(int id, T data)
        {
            throw new NotImplementedException();
        }
    }
}
