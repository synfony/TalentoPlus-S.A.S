using System.ComponentModel.DataAnnotations;

namespace TalentoPlusAPI.DTOs
{
    public class RegistroDto
    {
        [Required]
        public string Nombre { get; set; } = string.Empty;
        [Required]
        public string Documento { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Correo { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
        [Required]
        public int DepartamentoId { get; set; }
    }
}
