namespace TalentoPlusAPI.Models
{
    public class Empleado
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Documento { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public int DepartamentoId { get; set; }
        public Departamento? Departamento { get; set; }
    }
}
