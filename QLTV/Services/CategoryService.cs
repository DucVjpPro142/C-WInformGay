using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//mở thêm
using QLTV.Data;
using QLTV.Models;

namespace QLTV.Services
{
    public class CategoryService : BaseService<Category>
    {
        //định nghĩa thêm hàm Search và các hàm khác nếu cần
        public List<Category> Search(string keyword)
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                var query = db.Categories.AsQueryable();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    query = query.Where(c => c.CategoryName.Contains(keyword));
                }

                return query
                    .OrderBy(c => c.CategoryID)
                    .ToList();
            }
        }
    }
}
