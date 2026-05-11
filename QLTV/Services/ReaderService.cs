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
    public class ReaderService : BaseService<Reader>
    {
        public List<Reader> Search(string keyword = "", int type = 1)
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                var query = db.Readers.AsQueryable();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    keyword = keyword.Trim();

                    if (type == 1)
                        query = query.Where(r => r.ReaderName.Contains(keyword));
                    else
                        query = query.Where(r => r.Phone.Contains(keyword));
                }

                return query
                    .OrderBy(r => r.ReaderName)
                    .ToList();
            }
        }

        public bool PhoneExists(string phone, int readerID = 0)
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                return db.Readers.Any(r =>
                    r.Phone == phone &&
                    (readerID == 0 || r.ReaderID != readerID));
            }
        }

        public bool IsUsed(int readerID)
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                return db.BorrowRecords.Any(b => b.ReaderID == readerID);
            }
        }
    }
}
