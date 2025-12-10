using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using TalentoAdmin.Web.Repositories; // Add this using statement
using TalentoAdmin.Web.ViewModels;

namespace TalentoAdmin.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class AdminController : Controller
    {
        private readonly IEmployeeRepository _employeeRepository;

        public AdminController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<IActionResult> Index()
        {
            var allEmployees = await _employeeRepository.GetAllAsync();

            var viewModel = new DashboardViewModel
            {
                TotalEmployees = allEmployees.Count(),
                EmployeesOnVacation = allEmployees.Count(e => e.Status == "En Vacaciones"),
                ActiveEmployees = allEmployees.Count(e => e.Status == "Activo")
            };

            return View(viewModel);
        }
    }
}
