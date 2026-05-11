using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLTV.Services
{
    public interface ICrudService<T> where T : class
    {
        List<T> GetAll();

        T FindById(int id);

        void Add(T entity);

        void Update(T entity);

        void Delete(int id);
    }
}
