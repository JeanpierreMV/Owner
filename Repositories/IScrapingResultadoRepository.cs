using Uproyecto.DTOs.Scrapper;

namespace Uproyecto.Repositories
{
    public interface IScrapingResultadoRepository
    {
        Task InsertarOfertaAsync(int idFuenteScraping, OfertaScrapedDto oferta);
    }
}
