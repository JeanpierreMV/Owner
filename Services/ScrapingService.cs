using System.Text;
using Uproyecto.DTOs.Scrapper;
using Uproyecto.Services.Interfaces;

namespace Uproyecto.Services
{
    public class ScrapingService : IScrapingService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ScrapingService> _logger;

        public ScrapingService(HttpClient httpClient, ILogger<ScrapingService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<ScrapeResponse> ActivarScrapingAsync()
        {
            var content = new StringContent("{}", Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("/scrape", content);

            // Leer el contenido UNA sola vez, deserializándolo
            var result = await response.Content.ReadFromJsonAsync<ScrapeResponse>();

            if (!response.IsSuccessStatusCode || result == null || result.Status != "started")
            {
                var errorMsg = result?.Message ?? "Respuesta inválida o nula";
                _logger.LogError("Error al contactar el servicio Python. HTTP: {Status}, Status interno: {ScrapeStatus}, Mensaje: {Message}",
                    response.StatusCode, result?.Status, errorMsg);
                throw new Exception($"El servicio de scraping falló: {errorMsg}");
            }

            _logger.LogInformation("Señal de scraping enviada correctamente a Python. Status: {Status}, Message: {Message}",
                result.Status, result.Message);

            return result;
        }

    }
}
