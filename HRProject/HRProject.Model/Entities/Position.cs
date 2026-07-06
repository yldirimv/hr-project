using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRProject.Model.Entities
{
    public class Position
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string PositionName { get; set; }

        public decimal MinSalary { get; set; }
        public decimal MaxSalary { get; set; }

        public ICollection<Employee>? Employees { get; set; }
    }
}
