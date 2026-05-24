using Uproyecto.DTOs.Egresado;
using Uproyecto.Models;
namespace Uproyecto.Services.Interfaces
{
    public interface IEgresadoService
    {
        Task<Egresado> CreateAsync(EgresadoCreate dto);
    }
}
