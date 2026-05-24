using Uproyecto.Data;
using Uproyecto.Models;
namespace Uproyecto.Repositories
{
    public class EgresadoRepository : IEgresadoRepository
    {
        private readonly AppDbContext _context;

        public EgresadoRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Egresado> CreateAsync(Egresado egresado)
        {
            _context.Egresado.Add(egresado);
            await _context.SaveChangesAsync();
            return egresado;
        }   
    }
}
