using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Uproyecto.DTOs.Scrapper;
using Uproyecto.Services.Interfaces;

namespace Uproyecto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScrapingController : ControllerBase
    {
        private readonly IScrapingService _scrapingService;
        private readonly ILogger<ScrapingController> _logger;
        private readonly IScrapingResultadoService _service;

        public ScrapingController(IScrapingService scrapingService, ILogger<ScrapingController> logger, IScrapingResultadoService serivce)
        {
            _scrapingService = scrapingService;
            _logger = logger;
            _service = serivce;
        }

        [HttpPost("trigger")]
        public async Task<IActionResult> Trigger()
        {
            try
            {
                var result = await _scrapingService.ActivarScrapingAsync(); 
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al activar el scraping");
                return StatusCode(500, new { mensaje = "No se pudo contactar el servicio de scraping." });
            }

        }

        [HttpPost("resultado")]
        public async Task<IActionResult> RecibirResultado([FromBody] ScrapingResultadoDto resultado)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _service.ProcesarResultadoAsync(resultado);
                return Ok(new { mensaje = "Ofertas procesadas y guardadas correctamente." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar resultado del scraping.");
                return StatusCode(500, new { mensaje = "Error al procesar las ofertas." });
            }
        }
    }
}
