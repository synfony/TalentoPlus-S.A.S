using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TalentoPlusAPI.DTOs;
using TalentoPlusAPI.Models;
using TalentoPlusAPI.Repositories;
using TalentoPlusAPI.Services;
using System.Security.Claims;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using System.IO;
using Microsoft.EntityFrameworkCore; // For Include

namespace TalentoPlusAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpleadosController : ControllerBase
    {
        private readonly IEmpleadoRepository _empleadoRepository;
        private readonly IDepartamentoRepository _departamentoRepository;
        private readonly JwtService _jwtService; // Added JwtService

        public EmpleadosController(
            IEmpleadoRepository empleadoRepository,
            IDepartamentoRepository departamentoRepository,
            JwtService jwtService) // Injected JwtService
        {
            _empleadoRepository = empleadoRepository;
            _departamentoRepository = departamentoRepository;
            _jwtService = jwtService; // Assigned JwtService
        }

        // GET: api/Empleados/departamentos
        [HttpGet("departamentos")]
        public async Task<IActionResult> GetDepartamentos()
        {
            var deps = await _departamentoRepository.GetAllAsync();
            return Ok(deps);
        }

        // POST: api/Empleados/registro
        [HttpPost("registro")]
        public async Task<IActionResult> Registro([FromBody] RegistroDto dto, [FromServices] EmailService emailService) // Injected EmailService here
        {
            if (await _empleadoRepository.CorreoExistsAsync(dto.Correo))
            {
                return BadRequest("El correo ya está registrado");
            }

            var empleado = new Empleado
            {
                Nombre = dto.Nombre,
                Documento = dto.Documento,
                Correo = dto.Correo,
                DepartamentoId = dto.DepartamentoId,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            await _empleadoRepository.AddAsync(empleado);

            // Enviar correo real (considerar hacer esto en segundo plano o con un servicio de colas)
            await emailService.EnviarCorreoBienvenida(empleado.Correo, empleado.Nombre); // Using injected service

            return Ok("Registro exitoso, revisa tu correo.");
        }

        // POST: api/Empleados/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var empleado = await _empleadoRepository.GetByCorreoAndDocumentoAsync(dto.Correo, dto.Documento);
            if (empleado == null || !BCrypt.Net.BCrypt.Verify(dto.Password, empleado.PasswordHash))
            {
                return Unauthorized();
            }

            var token = _jwtService.GenerarToken(empleado); // Use injected JwtService
            return Ok(new { token });
        }

        // GET: api/Empleados/mi-informacion
        [Authorize]
        [HttpGet("mi-informacion")]
        public async Task<IActionResult> MiInformacion()
        {
            var empleadoIdClaim = User.FindFirst("id");
            if (empleadoIdClaim == null || !int.TryParse(empleadoIdClaim.Value, out int empleadoId))
            {
                return Unauthorized("Invalid employee ID in token.");
            }

            var empleado = await _empleadoRepository.GetEmpleadoWithDepartamentoByIdAsync(empleadoId);

            if (empleado == null)
            {
                return NotFound("Employee not found.");
            }

            return Ok(empleado);
        }

        // GET: api/Empleados/mi-hoja-vida
        [Authorize]
        [HttpGet("mi-hoja-vida")]
        public async Task<IActionResult> DescargarHojaVida()
        {
            var empleadoIdClaim = User.FindFirst("id");
            if (empleadoIdClaim == null || !int.TryParse(empleadoIdClaim.Value, out int empleadoId))
            {
                return Unauthorized("Invalid employee ID in token.");
            }

            var empleado = await _empleadoRepository.GetEmpleadoWithDepartamentoByIdAsync(empleadoId);

            if (empleado == null)
            {
                return NotFound("Employee not found.");
            }

            using var ms = new MemoryStream();
            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);
            var doc = new Document(pdf);

            doc.Add(new Paragraph($"Hoja de Vida de {empleado.Nombre}"));
            doc.Add(new Paragraph($"Documento: {empleado.Documento}"));
            doc.Add(new Paragraph($"Correo: {empleado.Correo}"));
            doc.Add(new Paragraph($"Departamento: {empleado.Departamento?.Nombre ?? "N/A"}")); // Null check for Departamento

            doc.Close();
            ms.Position = 0;

            return File(ms.ToArray(), "application/pdf", $"HojaDeVida_{empleado.Nombre}.pdf");
        }
    }
}
