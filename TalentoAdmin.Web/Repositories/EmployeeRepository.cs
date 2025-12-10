using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using TalentoAdmin.Web.Data;
using TalentoAdmin.Web.Models;

namespace TalentoAdmin.Web.Repositories
{
    public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Employee>> GetAllEmployeesWithDepartmentsAsync()
        {
            return await _context.Employees.Include(e => e.Department).ToListAsync();
        }

        public async Task<Employee?> GetEmployeeWithDepartmentByIdAsync(int id) // Changed to nullable
        {
            return await _context.Employees.Include(e => e.Department).FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Employee?> GetByDocumentIdAsync(string documentId) // Changed to nullable
        {
            return await _context.Employees.FirstOrDefaultAsync(e => e.DocumentId == documentId);
        }
    }
}
