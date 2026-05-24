using Uproyecto.DTOs.Scrapper;

namespace Uproyecto.Services.Interfaces
{
    public interface IScrapingResultadoService
    {
        Task ProcesarResultadoAsync(ScrapingResultadoDto resultado);
    }
}
