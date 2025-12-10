using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TalentoPlus.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public ICollection<Employee> Employees { get; set; }
    }
}
