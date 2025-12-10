namespace TalentoPlus.Models
{
    public class Admin : Person
    {
        // Foreign key to ApplicationUser
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
    }
}
