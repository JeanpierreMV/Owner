using Microsoft.AspNetCore.Mvc;
using Uproyecto.DTOs.Egresado;
using Uproyecto.DTOs.Empresa;
using Uproyecto.Services.Interfaces;

namespace Uproyecto.Controllers
{
    [ApiController]
    [Route("api/Egresado")]
    public class EgresadoController: ControllerBase
    {
        private readonly IEgresadoService _service;

        public EgresadoController(IEgresadoService service)
        {
            _service = service;
        }

        [HttpPost("createEg")]
        public async Task<IActionResult> Create([FromBody] EgresadoCreate dto)
        {
            var result = await _service.CreateAsync(dto);
            return Ok(result);
        }

    }
}
