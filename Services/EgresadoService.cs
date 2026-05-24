using Uproyecto.DTOs.Egresado;
using Uproyecto.DTOs.Empresa;
using Uproyecto.Models;
using Uproyecto.Repositories;
using Uproyecto.Services.Interfaces;

namespace Uproyecto.Services
{
    public class EgresadoService: IEgresadoService
    {
        private readonly IEgresadoRepository _repository;

        public EgresadoService(IEgresadoRepository repository)
        {
            _repository = repository;
        }   

        public async Task<Egresado> CreateAsync(EgresadoCreate dto)
        {
            var egresado = new Egresado
            {
                Id_carrera = dto.Id_carrera,
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Email = dto.Email,
                Telefono = dto.Telefono,
                Anio_egreso = dto.Anio_egreso
            };
            return await _repository.CreateAsync(egresado);
        }
    }
}
