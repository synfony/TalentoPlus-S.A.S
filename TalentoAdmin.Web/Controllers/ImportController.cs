using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using TalentoAdmin.Web.Services;

namespace TalentoAdmin.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class ImportController : Controller
    {
        private readonly ExcelImportService _importService;

        public ImportController(ExcelImportService importService)
        {
            _importService = importService;
        }

        public IActionResult Index()
        {
            return View("~/Views/Import/Index.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("File", "Please select a file to upload.");
                return View("~/Views/Import/Index.cshtml");
            }

            using (var stream = file.OpenReadStream())
            {
                var errorLog = await _importService.ImportData(stream);
                ViewBag.ErrorLog = errorLog;
            }

            return View("~/Views/Import/Results.cshtml");
        }
    }
}
