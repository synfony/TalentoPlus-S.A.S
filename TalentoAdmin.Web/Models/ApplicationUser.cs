using Microsoft.AspNetCore.Identity;

namespace TalentoAdmin.Web.Models
{
    // This class extends the default IdentityUser.
    // The relationship to the Admin profile data is defined in the Admin model
    // and configured in the ApplicationDbContext.
    public class ApplicationUser : IdentityUser
    {
    }
}
