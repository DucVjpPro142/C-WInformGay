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
        public DbSet<BorrowDetail> BorrowDetails { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Data Source=DESKTOP-PBLN8GD\DUCVJPPRO;Initial Catalog=LibraryDB;Integrated Security=True;TrustServerCertificate=True"
            );
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Khoá chính kép cho BorrowDetail
            modelBuilder.Entity<BorrowDetail>()
                .HasKey(bd => new { bd.BorrowID, bd.BookID });

            modelBuilder.Entity<BorrowDetail>()
                .HasOne(bd => bd.Borrow)
                .WithMany()
                .HasForeignKey(bd => bd.BorrowID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BorrowDetail>()
                .HasOne(bd => bd.Book)
                .WithMany()
                .HasForeignKey(bd => bd.BookID);
        }
    }
}
