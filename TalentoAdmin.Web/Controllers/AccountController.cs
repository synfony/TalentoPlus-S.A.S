using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TalentoAdmin.Web.Data;
using TalentoAdmin.Web.ViewModels;
using TalentoAdmin.Web.Models;
using TalentoAdmin.Web.Repositories; // Add this using statement

namespace TalentoAdmin.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IAdminRepository _adminRepository; // Use IAdminRepository

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IAdminRepository adminRepository) // Inject IAdminRepository
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _adminRepository = adminRepository; // Assign to the new field
        }

        // GET: Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: Register
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Administrator");

                var admin = new Admin
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    DocumentId = model.DocumentId,
                    Address = model.Address,
                    PhoneNumber = model.PhoneNumber,
                    UserId = user.Id
                };

                await _adminRepository.AddAsync(admin); // Use repository to add admin

                await _signInManager.SignInAsync(user, isPersistent: false);

                return RedirectToAction("Index", "Admin");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // GET: Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null && await _userManager.IsInRoleAsync(user, "Administrator"))
                {
                    return RedirectToAction("Index", "Admin");
                }
            }

            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }
    }
}
