using Uproyecto.DTOs.Scrapper;
using Uproyecto.Repositories;
using Uproyecto.Services.Interfaces;

namespace Uproyecto.Services
{
    public class ScrapingResultadoService : IScrapingResultadoService
    {
        private readonly IScrapingResultadoRepository _repo;
        private readonly ILogger<ScrapingResultadoService> _logger;

        public ScrapingResultadoService(IScrapingResultadoRepository repo, ILogger<ScrapingResultadoService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task ProcesarResultadoAsync(ScrapingResultadoDto resultado)
        {
            if (resultado.Ofertas == null || resultado.Ofertas.Count == 0)
            {
                _logger.LogWarning("Python envió resultado vacío para fuente {IdFuente}.", resultado.IdFuenteScraping);
                return;
            }

            _logger.LogInformation("Procesando {Total} ofertas de fuente {IdFuente}.",
                resultado.Ofertas.Count, resultado.IdFuenteScraping);

            int insertadas = 0;
            int errores = 0;

            foreach (var oferta in resultado.Ofertas)
            {
                try
                {
                    await _repo.InsertarOfertaAsync(resultado.IdFuenteScraping, oferta);
                    insertadas++;
                }
                catch (Exception ex)
                {
                    errores++;
                    _logger.LogError(ex, "Error al insertar oferta '{Titulo}' de '{Empresa}'.",
                        oferta.Titulo, oferta.NombreEmpresa);
                    // Continúa con la siguiente oferta aunque una falle
                }
            }

            _logger.LogInformation("Finalizado — Insertadas: {Insertadas} | Errores: {Errores}.",
                insertadas, errores);
        }
    }
}
