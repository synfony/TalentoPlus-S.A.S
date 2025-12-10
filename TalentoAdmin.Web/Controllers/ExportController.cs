using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using QuestPDF.Fluent; // Add QuestPDF using statements
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TalentoAdmin.Web.Models; // Ensure Employee model is accessible
using TalentoAdmin.Web.Repositories; // Add this using statement

namespace TalentoAdmin.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class ExportController : Controller
    {
        private readonly IEmployeeRepository _employeeRepository;

        public ExportController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        // GET: Export/GenerateCvAsPdf/5
        public async Task<IActionResult> GenerateCvAsPdf(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _employeeRepository.GetEmployeeWithDepartmentByIdAsync(id.Value);

            if (employee == null)
            {
                return NotFound();
            }

            // Generate PDF using QuestPDF
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header()
                        .Text($"Hoja de Vida: {employee.FirstName} {employee.LastName}")
                        .SemiBold().FontSize(24).AlignCenter().FontColor(Colors.Blue.Medium);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(x =>
                        {
                            x.Spacing(10);

                            x.Item().Text("Datos Personales").SemiBold().FontSize(16).Underline();
                            x.Item().Text($"Nombre Completo: {employee.FirstName} {employee.LastName}");
                            x.Item().Text($"Documento de Identidad: {employee.DocumentId}");
                            x.Item().Text($"Dirección: {employee.Address}");
                            x.Item().Text($"Teléfono: {employee.PhoneNumber}");

                            x.Item().PaddingTop(10).Text("Información Laboral").SemiBold().FontSize(16).Underline();
                            x.Item().Text($"Departamento: {employee.Department?.Name ?? "N/A"}");
                            x.Item().Text($"Cargo (Estado): {employee.Status}");
                            x.Item().Text($"Salario: {employee.Salary:C}");
                            x.Item().Text($"Fecha de Contratación: {employee.HireDate:dd/MM/yyyy}");

                            x.Item().PaddingTop(10).Text("Nivel Educativo").SemiBold().FontSize(16).Underline();
                            x.Item().Text($"{employee.EducationLevel}");

                            x.Item().PaddingTop(10).Text("Perfil Profesional").SemiBold().FontSize(16).Underline();
                            x.Item().Text($"{employee.Profile}");
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Página ").FontSize(10);
                            x.CurrentPageNumber().FontSize(10);
                            x.Span(" de ").FontSize(10);
                            x.TotalPages().FontSize(10); // Corrected from TotalPageCount()
                        });
                });
            });

            var pdfBytes = document.GeneratePdf();
            return File(pdfBytes, "application/pdf", $"CV_{employee.LastName}_{employee.FirstName}.pdf");
        }
    }
}
