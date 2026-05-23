using System.ComponentModel.DataAnnotations.Schema;

namespace QLTV.Models
{
    [Table("BorrowDetail")]
    public class BorrowDetail
    {
        public int BorrowID { get; set; }

        public int BookID { get; set; }

        public int Quantity { get; set; }

        // Navigation
        public BorrowRecord Borrow { get; set; }

        public Book Book { get; set; }
    }
}
