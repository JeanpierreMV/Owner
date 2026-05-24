using Uproyecto.Models;

namespace Uproyecto.Repositories
{
    public interface IEgresadoRepository
    {
        Task<Egresado> CreateAsync(Egresado egresado);
    }
}
