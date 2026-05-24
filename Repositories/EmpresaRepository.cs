using Uproyecto.Data;
using Uproyecto.Models;

namespace Uproyecto.Repositories
{
    public class EmpresaRepository : IEmpresaRepository
    {
        private readonly AppDbContext _context;

        public EmpresaRepository(AppDbContext _context)
        {
            this._context = _context;
        }

        public async Task<Empresa> CreateAsync(Empresa empresa)
        {
            _context.Empresa.Add(empresa);
            await _context.SaveChangesAsync();
            return empresa;
        }
    }
}
