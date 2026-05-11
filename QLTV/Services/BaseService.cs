using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//mở thêm
using Microsoft.EntityFrameworkCore;
using QLTV.Data;

namespace QLTV.Services
{
    public class BaseService<T> : ICrudService<T> where T : class
    {
        public virtual List<T> GetAll()
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                return db.Set<T>().ToList();
            }
        }

        public virtual T FindById(int id)
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                return db.Set<T>().Find(id);
            }
        }

        public virtual void Add(T entity)
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                db.Set<T>().Add(entity);
                db.SaveChanges();
            }
        }

        public virtual void Update(T entity)
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                db.Set<T>().Update(entity);
                db.SaveChanges();
            }
        }

        public virtual void Delete(int id)
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                T entity = db.Set<T>().Find(id);

                if (entity == null)
                    return;

                db.Set<T>().Remove(entity);
                db.SaveChanges();
            }
        }
    }
}
