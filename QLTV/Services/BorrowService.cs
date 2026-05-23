using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using QLTV.Data;
using QLTV.Models;

namespace QLTV.Services
{
    /// <summary>
    /// Một dòng kết quả của báo cáo doanh thu.
    /// </summary>
    public class RevenueReportRow
    {
        public string Period { get; set; }
        public int BorrowCount { get; set; }
        public int TotalBooks { get; set; }
        public decimal BaseFee { get; set; }
        public decimal LateFee { get; set; }
        public decimal TotalRevenue { get { return BaseFee + LateFee; } }
    }

    /// <summary>
    /// Một dòng trong giỏ sách khi lập phiếu mượn (dùng cho UI).
    /// </summary>
    public class BorrowItem
    {
        public int BookID { get; set; }
        public string BookTitle { get; set; }
        public string Author { get; set; }
        public int Quantity { get; set; }
        public int Available { get; set; }
    }

    /// <summary>
    /// Thông tin hiển thị danh sách phiếu mượn (kèm tên độc giả, nhân viên).
    /// </summary>
    public class BorrowView
    {
        public int BorrowID { get; set; }
        public string ReaderName { get; set; }
        public string EmployeeName { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public int TotalBooks { get; set; }
        public string Status { get { return ReturnDate.HasValue ? "Đã trả" : "Đang mượn"; } }
    }

    public class BorrowService : BaseService<BorrowRecord>
    {
        // ============================================================
        // DASHBOARD / REPORT
        // ============================================================
        public List<BorrowRecord> GetRecent(int top = 5)
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                return db.BorrowRecords
                    .Include(b => b.Reader)
                    .OrderByDescending(b => b.BorrowDate)
                    .Take(top)
                    .ToList();
            }
        }

        public decimal GetTotalRevenue(DateTime from, DateTime to, out int borrowCount)
        {
            DateTime fromDay = from.Date;
            DateTime toDay = to.Date.AddDays(1).AddSeconds(-1);

            using (LibraryDbContext db = new LibraryDbContext())
            {
                var list = db.BorrowRecords
                    .Where(b => b.BorrowDate >= fromDay && b.BorrowDate <= toDay)
                    .ToList();

                borrowCount = list.Count;
                decimal total = 0m;
                foreach (var b in list)
                    total += ComputeBaseFee(b) + ComputeLateFee(b);
                return total;
            }
        }

        public List<RevenueReportRow> GetRevenueReport(DateTime from, DateTime to, RevenueGroupBy groupBy)
        {
            DateTime fromDay = from.Date;
            DateTime toDay = to.Date.AddDays(1).AddSeconds(-1);

            using (LibraryDbContext db = new LibraryDbContext())
            {
                var list = db.BorrowRecords
                    .Where(b => b.BorrowDate >= fromDay && b.BorrowDate <= toDay)
                    .ToList();

                var enriched = list.Select(b => new EnrichedBorrow
                {
                    Record = b,
                    BaseFee = ComputeBaseFee(b),
                    LateFee = ComputeLateFee(b)
                }).ToList();

                IEnumerable<IGrouping<string, EnrichedBorrow>> groups;
                if (groupBy == RevenueGroupBy.Day)
                {
                    groups = enriched
                        .GroupBy(x => x.Record.BorrowDate.ToString("dd/MM/yyyy"))
                        .OrderBy(g => DateTime.ParseExact(g.Key, "dd/MM/yyyy", CultureInfo.InvariantCulture));
                }
                else if (groupBy == RevenueGroupBy.Month)
                {
                    groups = enriched
                        .GroupBy(x => x.Record.BorrowDate.ToString("MM/yyyy"))
                        .OrderBy(g => DateTime.ParseExact("01/" + g.Key, "dd/MM/yyyy", CultureInfo.InvariantCulture));
                }
                else
                {
                    groups = enriched
                        .GroupBy(x => x.Record.BorrowDate.Year.ToString())
                        .OrderBy(g => g.Key);
                }

                var result = new List<RevenueReportRow>();
                foreach (var g in groups)
                {
                    int count = 0;
                    int books = 0;
                    decimal baseFee = 0m;
                    decimal lateFee = 0m;
                    foreach (var x in g)
                    {
                        count++;
                        books += x.Record.TotalBooks;
                        baseFee += x.BaseFee;
                        lateFee += x.LateFee;
                    }
                    result.Add(new RevenueReportRow
                    {
                        Period = g.Key,
                        BorrowCount = count,
                        TotalBooks = books,
                        BaseFee = baseFee,
                        LateFee = lateFee
                    });
                }
                return result;
            }
        }

        // ============================================================
        // BORROW / RETURN
        // ============================================================

        /// <summary>
        /// Tạo mới một phiếu mượn cùng các đầu sách. Tự giảm tồn kho và tăng BorrowCount của độc giả.
        /// </summary>
        public int CreateBorrow(int readerID, int employeeID, DateTime borrowDate,
            IEnumerable<BorrowItem> items)
        {
            if (items == null) throw new ArgumentNullException(nameof(items));

            var list = items.Where(i => i.Quantity > 0).ToList();
            if (list.Count == 0)
                throw new InvalidOperationException("Phiếu mượn phải có ít nhất 1 đầu sách.");

            using (LibraryDbContext db = new LibraryDbContext())
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    // Kiểm tra tồn kho
                    foreach (var it in list)
                    {
                        var book = db.Books.Find(it.BookID);
                        if (book == null)
                            throw new InvalidOperationException($"Sách ID {it.BookID} không tồn tại.");
                        if (book.Quantity < it.Quantity)
                            throw new InvalidOperationException(
                                $"Sách \"{book.BookTitle}\" chỉ còn {book.Quantity} cuốn, không đủ để mượn {it.Quantity}.");
                    }

                    // Tạo header
                    var record = new BorrowRecord
                    {
                        ReaderID = readerID,
                        EmployeeID = employeeID,
                        BorrowDate = borrowDate,
                        ReturnDate = null,
                        TotalBooks = list.Sum(x => x.Quantity)
                    };
                    db.BorrowRecords.Add(record);
                    db.SaveChanges();

                    // Ghi chi tiết và giảm tồn
                    foreach (var it in list)
                    {
                        db.BorrowDetails.Add(new BorrowDetail
                        {
                            BorrowID = record.BorrowID,
                            BookID = it.BookID,
                            Quantity = it.Quantity
                        });

                        var book = db.Books.Find(it.BookID);
                        book.Quantity -= it.Quantity;
                    }

                    // Tăng số lần mượn của độc giả
                    var reader = db.Readers.Find(readerID);
                    if (reader != null) reader.BorrowCount += 1;

                    db.SaveChanges();
                    tran.Commit();
                    return record.BorrowID;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        /// Trả sách: cập nhật ReturnDate và hoàn lại tồn kho.
        /// </summary>
        public void ReturnBorrow(int borrowID, DateTime returnDate)
        {
            using (LibraryDbContext db = new LibraryDbContext())
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    var record = db.BorrowRecords.Find(borrowID);
                    if (record == null)
                        throw new InvalidOperationException("Phiếu mượn không tồn tại.");
                    if (record.ReturnDate.HasValue)
                        throw new InvalidOperationException("Phiếu mượn này đã được trả trước đó.");
                    if (returnDate.Date < record.BorrowDate.Date)
                        throw new InvalidOperationException("Ngày trả không được trước ngày mượn.");

                    record.ReturnDate = returnDate;

                    var details = db.BorrowDetails
                        .Where(d => d.BorrowID == borrowID)
                        .ToList();

                    foreach (var d in details)
                    {
                        var book = db.Books.Find(d.BookID);
                        if (book != null) book.Quantity += d.Quantity;
                    }

                    db.SaveChanges();
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public List<BorrowView> Search(string keyword = "", bool onlyActive = false)
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                var query = db.BorrowRecords
                    .Include(b => b.Reader)
                    .Include(b => b.Employee)
                    .AsQueryable();

                if (onlyActive)
                    query = query.Where(b => b.ReturnDate == null);

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    keyword = keyword.Trim();
                    query = query.Where(b =>
                        b.Reader.ReaderName.Contains(keyword) ||
                        b.Reader.Phone.Contains(keyword));
                }

                return query
                    .OrderByDescending(b => b.BorrowDate)
                    .Select(b => new BorrowView
                    {
                        BorrowID = b.BorrowID,
                        ReaderName = b.Reader != null ? b.Reader.ReaderName : "",
                        EmployeeName = b.Employee != null ? b.Employee.EmployeeName : "",
                        BorrowDate = b.BorrowDate,
                        ReturnDate = b.ReturnDate,
                        TotalBooks = b.TotalBooks
                    })
                    .ToList();
            }
        }

        public List<BorrowDetail> GetDetails(int borrowID)
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                return db.BorrowDetails
                    .Include(d => d.Book)
                    .Where(d => d.BorrowID == borrowID)
                    .ToList();
            }
        }

        // ============================================================
        // Helpers
        // ============================================================
        private class EnrichedBorrow
        {
            public BorrowRecord Record { get; set; }
            public decimal BaseFee { get; set; }
            public decimal LateFee { get; set; }
        }

        private static decimal ComputeBaseFee(BorrowRecord b)
        {
            return b.TotalBooks * FeeConfig.BookFee;
        }

        private static decimal ComputeLateFee(BorrowRecord b)
        {
            DateTime endDate = b.ReturnDate ?? DateTime.Now;
            int days = (int)(endDate.Date - b.BorrowDate.Date).TotalDays;
            int lateDays = days - FeeConfig.StandardBorrowDays;
            if (lateDays <= 0) return 0m;
            return lateDays * FeeConfig.LateFeePerDay * b.TotalBooks;
        }
    }
}
