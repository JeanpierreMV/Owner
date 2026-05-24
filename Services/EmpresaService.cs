using Uproyecto.DTOs.Empresa;
using Uproyecto.Models;
using Uproyecto.Repositories;
using Uproyecto.Services.Interfaces;

namespace Uproyecto.Services
{
    public class EmpresaService  : IEmpresaService
    {
        private readonly IEmpresaRepository _repository;

        public EmpresaService(IEmpresaRepository repository)
        {
            _repository = repository;
        }

        public async Task<Empresa> CreateAsync(EmpresaCreate dto)
        {
            var empresa = new Empresa
            {
                Nombre = dto.Nombre,
                Sector = dto.Sector,
                Direccion = dto.Direccion,
                Contacto_nombre = dto.Contacto_nombre,
                Email = dto.Email,
                Telefono = dto.Telefono,
                Sitio_web = dto.Sitio_web,
                Es_registrada = true
            };

            return await _repository.CreateAsync(empresa);
        }
    }
}
