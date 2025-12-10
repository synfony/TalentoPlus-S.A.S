using System.ComponentModel.DataAnnotations;

namespace TalentoAdmin.Web.Models
{
    public abstract class Person
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string DocumentId { get; set; } = string.Empty;
        
        public string Address { get; set; } = string.Empty;
        
        public string PhoneNumber { get; set; } = string.Empty;
    }
}
