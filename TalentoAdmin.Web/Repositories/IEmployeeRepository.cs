using System.Collections.Generic;
using System.Threading.Tasks;
using TalentoAdmin.Web.Models;

namespace TalentoAdmin.Web.Repositories
{
    public interface IEmployeeRepository : IGenericRepository<Employee>
    {
        Task<IEnumerable<Employee>> GetAllEmployeesWithDepartmentsAsync();
        Task<Employee?> GetEmployeeWithDepartmentByIdAsync(int id); // Changed to nullable
        Task<Employee?> GetByDocumentIdAsync(string documentId); // Changed to nullable
    }
}
