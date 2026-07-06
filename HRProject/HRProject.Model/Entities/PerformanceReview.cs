using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRProject.Model.Entities
{
    public class PerformanceReview
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("EmployeeId")]
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        [Required]
        public DateTime ReviewDate { get; set; }

        [Range(1, 5)]
        public int Score { get; set; }

        public string? Comments { get; set; }

        public string? ReviewedBy { get; set; }  // değerlendirmeyi yapan admin'in adı
    }
}
