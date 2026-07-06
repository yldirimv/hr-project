using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRProject.Model.Entities
{
    public class LeaveRequest
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("EmployeeId")]
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        [Required]
        public string LeaveType { get; set; }  // Yıllık / Mazeret / Hastalık izin türü

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public string? Reason { get; set; }

        [Required]
        public string Status { get; set; } = "Beklemede";  // Beklemede / Onaylandı / Reddedildi default olarak beklemede gelir

        public DateTime RequestDate { get; set; } = DateTime.Now;
    }
}
