using Uproyecto.Models;

namespace Uproyecto.Repositories
{
    public interface IEmpresaRepository
    {
        Task<Empresa> CreateAsync(Empresa empresa);
    }
}
