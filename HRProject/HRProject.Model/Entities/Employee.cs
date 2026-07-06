using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRProject.Model.Entities
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }
        public string? TCNo { get; set; }
        public string? Photo { get; set; }
        public DateTime BirthDate { get; set; }
        public DateTime HireDate { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public decimal BaseSalary { get; set; }
        public bool IsActive { get; set; } = true;
        public string? UserId { get; set; }

        [ForeignKey("DepartmentId")]
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        [ForeignKey("PositionId")]
        public int PositionId { get; set; }
        public Position? Position { get; set; }

        public ICollection<AttendanceRecord>? AttendanceRecords { get; set; }
        public ICollection<LeaveRequest>? LeaveRequests { get; set; }
        public ICollection<Payroll>? Payrolls { get; set; }
        public ICollection<Training>? Trainings { get; set; }
        public ICollection<PerformanceReview>? PerformanceReviews { get; set; }
    }
}
