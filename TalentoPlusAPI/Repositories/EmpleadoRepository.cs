using Microsoft.EntityFrameworkCore;
using TalentoPlusAPI.Models;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace TalentoPlusAPI.Repositories
{
    public class EmpleadoRepository : GenericRepository<Empleado>, IEmpleadoRepository
    {
        public EmpleadoRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Empleado?> GetByCorreoAsync(string correo)
        {
            return await _context.Empleados.FirstOrDefaultAsync(e => e.Correo == correo);
        }

        public async Task<Empleado?> GetByCorreoAndDocumentoAsync(string correo, string documento)
        {
            return await _context.Empleados.FirstOrDefaultAsync(e => e.Correo == correo && e.Documento == documento);
        }

        public async Task<Empleado?> GetEmpleadoWithDepartamentoByIdAsync(int id)
        {
            return await _context.Empleados.Include(e => e.Departamento).FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<bool> CorreoExistsAsync(string correo)
        {
            return await _context.Empleados.AnyAsync(e => e.Correo == correo);
        }
    }
}
