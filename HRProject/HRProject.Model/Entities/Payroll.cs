using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRProject.Model.Entities
{
    public class Payroll
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("EmployeeId")]
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        [Required]
        public int Month { get; set; }   // 1-12

        [Required]
        public int Year { get; set; }

        [Required]
        public decimal GrossSalary { get; set; }

        public decimal Deductions { get; set; } //kesinti olursa

        [Required]
        public decimal NetSalary { get; set; }

        public DateTime PaymentDate { get; set; }
    }
}
