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
    [Table("Book")]
    public class Book
    {
        [Key]
        public int BookID { get; set; }

        public int CategoryID { get; set; }

        public int PublisherID { get; set; }

        [Required]
        [MaxLength(100)]
        public string BookTitle { get; set; }

        [MaxLength(50)]
        public string Author { get; set; }

        public int PublishYear { get; set; }

        public int Quantity { get; set; }

        [MaxLength(250)]
        public string Description { get; set; }

        // Navigation properties
        public Category Category { get; set; }

        public Publisher Publisher { get; set; }
    }
}
