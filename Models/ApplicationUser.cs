using Microsoft.AspNetCore.Identity;

namespace TalentoPlus.Models
{
    public class ApplicationUser : IdentityUser
    {
        public int AdminId { get; set; }
        public Admin Admin { get; set; } = null!;
    }
}
