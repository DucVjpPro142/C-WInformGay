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
    [Table("Employee")]
    public class Employee
    {
        [Key]
        public int EmployeeID { get; set; }

        [Required]
        [MaxLength(50)]
        public string EmployeeName { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public int? Gender { get; set; }

        [MaxLength(150)]
        public string Address { get; set; }

        [Required]
        [MaxLength(12)]
        public string Phone { get; set; }

        [MaxLength(50)]
        public string Email { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [MaxLength(50)]
        public string Description { get; set; }
    }
}
