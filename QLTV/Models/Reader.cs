using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//mở thêm
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLTV.Models
{
    [Table("Reader")]
    public class Reader
    {
        [Key]
        public int ReaderID { get; set; }

        [Required]
        [MaxLength(50)]
        public string ReaderName { get; set; }

        [MaxLength(250)]
        public string Address { get; set; }

        [MaxLength(11)]
        public string Phone { get; set; }

        [MaxLength(30)]
        public string Email { get; set; }

        public int BorrowCount { get; set; } = 0;
    }
}
