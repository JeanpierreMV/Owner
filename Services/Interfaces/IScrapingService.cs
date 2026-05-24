using Uproyecto.DTOs.Scrapper;
namespace Uproyecto.Services.Interfaces
{
    public interface IScrapingService
    {
        Task<ScrapeResponse> ActivarScrapingAsync();
    }
}
