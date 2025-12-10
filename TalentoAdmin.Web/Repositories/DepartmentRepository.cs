using TalentoAdmin.Web.Data;
using TalentoAdmin.Web.Models;

namespace TalentoAdmin.Web.Repositories
{
    public class DepartmentRepository : GenericRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(ApplicationDbContext context) : base(context)
        {
        }

        // Implement any Department-specific methods here
    }
}
