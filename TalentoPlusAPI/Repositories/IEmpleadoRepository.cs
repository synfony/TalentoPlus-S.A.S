using TalentoPlusAPI.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace TalentoPlusAPI.Repositories
{
    public interface IEmpleadoRepository : IGenericRepository<Empleado>
    {
        Task<Empleado?> GetByCorreoAsync(string correo);
        Task<Empleado?> GetByCorreoAndDocumentoAsync(string correo, string documento);
        Task<Empleado?> GetEmpleadoWithDepartamentoByIdAsync(int id);
        Task<bool> CorreoExistsAsync(string correo);
    }
}
