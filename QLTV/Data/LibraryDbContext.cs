using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//mở thêm
using Microsoft.EntityFrameworkCore;
using QLTV.Models;

namespace QLTV.Data
{
    public class LibraryDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Reader> Readers { get; set; }
        public DbSet<BorrowRecord> BorrowRecords { get; set; }

        //cấu hình cách DbContext kết nối tới database.
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Data Source=DESKTOP-PBLN8GD\DUCVJPPRO;Initial Catalog=LibraryDB;Integrated Security=True;TrustServerCertificate=True"
            );
        }        
    }
}
