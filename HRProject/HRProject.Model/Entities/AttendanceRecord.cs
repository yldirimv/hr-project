using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRProject.Model.Entities
{
    public class AttendanceRecord
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("EmployeeId")]
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        [Required]
        public DateTime Date { get; set; }

        public TimeSpan? CheckIn { get; set; } //saat girişi gerekli değil direkt status da güncellenebilir
        public TimeSpan? CheckOut { get; set; }

        [Required]
        public string Status { get; set; } = "Tam gün";  // Tam gün / Yarım gün / İzinli / Devamsız
    }
}
