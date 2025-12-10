using System;
using System.ComponentModel.DataAnnotations;

namespace TalentoPlus.Models
{
    public class Employee : Person
    {
        public decimal Salary { get; set; }

        public DateTime HireDate { get; set; }

        public string Status { get; set; }

        public string EducationLevel { get; set; }

        public string Profile { get; set; }

        public int DepartmentId { get; set; }
        public Department Department { get; set; }
    }
}
