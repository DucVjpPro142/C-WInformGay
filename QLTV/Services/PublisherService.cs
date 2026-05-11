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
    public class PublisherService : BaseService<Publisher>
    {
        public List<Publisher> Search(string keyword = "", int type = 1)
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                var query = db.Publishers.AsQueryable();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    keyword = keyword.Trim();

                    if (type == 1)
                        query = query.Where(p => p.PublisherName.Contains(keyword));
                    else
                        query = query.Where(p => p.Phone.Contains(keyword));
                }

                return query
                    .OrderBy(p => p.PublisherID)
                    .ToList();
            }
        }
        public bool NameExists(string publisherName, int publisherID = 0)
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                return db.Publishers.Any(p =>
                    p.PublisherName == publisherName &&
                    (publisherID == 0 || p.PublisherID != publisherID));
            }
        }
        public bool IsUsed(int publisherID)
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                return db.Books.Any(b => b.PublisherID == publisherID);
            }
        }
    }
}
