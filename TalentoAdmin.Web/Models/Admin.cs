namespace TalentoAdmin.Web.Models
{
    public class Admin : Person
    {
        // Foreign key to ApplicationUser
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }
    }
}
