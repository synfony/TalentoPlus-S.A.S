using System;
using System.ComponentModel.DataAnnotations;

namespace TalentoAdmin.Web.Models
{
    public class Employee : Person
    {
        public decimal Salary { get; set; }

        private DateTime _hireDate;
        public DateTime HireDate
        {
            get => _hireDate;
            set => _hireDate = DateTime.SpecifyKind(value, DateTimeKind.Utc);
        }

        public string Status { get; set; } = string.Empty;

        public string EducationLevel { get; set; } = string.Empty;

        public string Profile { get; set; } = string.Empty;

        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
    }
}
