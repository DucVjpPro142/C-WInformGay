using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using QLTV.Data;
using QLTV.Models;

namespace QLTV.Services
{
    public class BookService : BaseService<Book>
    {
        public List<Book> GetAllWithDetails()
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                return db.Books
                    .Include(b => b.Category)
                    .Include(b => b.Publisher)
                    .OrderBy(b => b.BookTitle)
                    .ToList();
            }
        }

        public List<Book> Search(string keyword = "")
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                var query = db.Books.AsQueryable();
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    keyword = keyword.Trim();
                    query = query.Where(b =>
                        b.BookTitle.Contains(keyword) ||
                        b.Author.Contains(keyword));
                }
                return query
                    .Include(b => b.Category)
                    .Include(b => b.Publisher)
                    .OrderBy(b => b.BookTitle)
                    .ToList();
            }
        }

        public int GetAvailableQuantity(int bookID)
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                var book = db.Books.Find(bookID);
                return book?.Quantity ?? 0;
            }
        }
    }
}
