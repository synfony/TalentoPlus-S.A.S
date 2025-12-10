using TalentoAdmin.Web.Data;
using TalentoAdmin.Web.Models;

namespace TalentoAdmin.Web.Repositories
{
    public class AdminRepository : GenericRepository<Admin>, IAdminRepository
    {
        public AdminRepository(ApplicationDbContext context) : base(context)
        {
        }

        // Implement any Admin-specific methods here
    }
}
