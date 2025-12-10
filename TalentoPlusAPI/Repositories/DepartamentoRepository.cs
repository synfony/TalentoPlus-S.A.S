using TalentoPlusAPI.Models;

namespace TalentoPlusAPI.Repositories
{
    public class DepartamentoRepository : GenericRepository<Departamento>, IDepartamentoRepository
    {
        public DepartamentoRepository(AppDbContext context) : base(context)
        {
        }
    }
}
