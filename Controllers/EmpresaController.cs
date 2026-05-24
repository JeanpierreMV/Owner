using Microsoft.AspNetCore.Mvc;
using Uproyecto.DTOs.Empresa;
using Uproyecto.Services.Interfaces;

namespace Uproyecto.Controllers
{
    [ApiController]
    [Route("api/Empresa")]
    public class EmpresaController : ControllerBase
    {
        private readonly IEmpresaService _service;

        public EmpresaController(IEmpresaService service)
        {
            _service = service;
        }

        [HttpPost("createE")]
        public async Task<IActionResult> Create([FromBody] EmpresaCreate dto)
        {
            var result = await _service.CreateAsync(dto);
            return Ok(result);
        }

    }
}
