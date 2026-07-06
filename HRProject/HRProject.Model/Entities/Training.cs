using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRProject.Model.Entities
{
    public class Training
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("EmployeeId")]
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        [Required]
        public string TrainingName { get; set; }

        public string? TrainingUrl { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public string? Certificate { get; set; }

        public bool IsCompleted { get; set; } = false;
    }
}