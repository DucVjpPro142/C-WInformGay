using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLTV.Models
{
    [Table("BorrowRecord")]
    public class BorrowRecord
    {
        [Key]
        public int BorrowID { get; set; }

        public int EmployeeID { get; set; }

        public int ReaderID { get; set; }

        public DateTime BorrowDate { get; set; }

        public DateTime? ReturnDate { get; set; }  // cho phép NULL (chưa trả)

        public int TotalBooks { get; set; }

        // Navigation properties
        public Employee Employee { get; set; }

        public Reader Reader { get; set; }
    }
}
