using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using TalentoAdmin.Web.Data;
using TalentoAdmin.Web.Models;
using TalentoAdmin.Web.Repositories; // Add this using statement

namespace TalentoAdmin.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class CrudEmpleoyerController : Controller
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IDepartmentRepository _departmentRepository;

        public CrudEmpleoyerController(IEmployeeRepository employeeRepository, IDepartmentRepository departmentRepository)
        {
            _employeeRepository = employeeRepository;
            _departmentRepository = departmentRepository;
        }

        // GET: CrudEmpleoyer
        public async Task<IActionResult> Index()
        {
            var employees = await _employeeRepository.GetAllEmployeesWithDepartmentsAsync();
            return View(employees);
        }

        // GET: CrudEmpleoyer/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _employeeRepository.GetEmployeeWithDepartmentByIdAsync(id.Value);
            
            if (employee == null) return NotFound();

            return View(employee);
        }

        // GET: CrudEmpleoyer/Create
        public async Task<IActionResult> Create()
        {
            ViewData["DepartmentId"] = new SelectList(await _departmentRepository.GetAllAsync(), "Id", "Name");
            return View();
        }

        // POST: CrudEmpleoyer/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Salary,HireDate,Status,EducationLevel,Profile,DepartmentId,FirstName,LastName,DocumentId,Address,PhoneNumber")] Employee employee)
        {
            if (ModelState.IsValid)
            {
                await _employeeRepository.AddAsync(employee);
                return RedirectToAction(nameof(Index));
            }
            ViewData["DepartmentId"] = new SelectList(await _departmentRepository.GetAllAsync(), "Id", "Name", employee.DepartmentId);
            return View(employee);
        }

        // GET: CrudEmpleoyer/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _employeeRepository.GetByIdAsync(id.Value);
            if (employee == null) return NotFound();

            ViewData["DepartmentId"] = new SelectList(await _departmentRepository.GetAllAsync(), "Id", "Name", employee.DepartmentId);
            return View(employee);
        }

        // POST: CrudEmpleoyer/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Salary,HireDate,Status,EducationLevel,Profile,DepartmentId,FirstName,LastName,DocumentId,Address,PhoneNumber")] Employee employee)
        {
            if (id != employee.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _employeeRepository.UpdateAsync(employee);
                }
                catch (DbUpdateConcurrencyException)
                {
                    // This check needs to be adapted if the repository doesn't expose IQueryable
                    // For now, we'll assume the update operation in the repository handles concurrency.
                    // If not, a specific method like EmployeeExists(id) would be needed in the repository.
                    var existingEmployee = await _employeeRepository.GetByIdAsync(employee.Id);
                    if (existingEmployee == null)
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["DepartmentId"] = new SelectList(await _departmentRepository.GetAllAsync(), "Id", "Name", employee.DepartmentId);
            return View(employee);
        }

        // GET: CrudEmpleoyer/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _employeeRepository.GetEmployeeWithDepartmentByIdAsync(id.Value);

            if (employee == null) return NotFound();

            return View(employee);
        }

        // POST: CrudEmpleoyer/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _employeeRepository.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
