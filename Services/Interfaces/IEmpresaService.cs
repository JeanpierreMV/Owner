using Uproyecto.DTOs.Empresa;
using Uproyecto.Models;

namespace Uproyecto.Services.Interfaces
{
    public interface IEmpresaService
    {
        Task<Empresa> CreateAsync(EmpresaCreate dto);
    }
}
