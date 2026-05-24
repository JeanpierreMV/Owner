namespace Uproyecto.DTOs.Scrapper
{
    public class ScrapingResultadoDto
    {
        public int IdFuenteScraping { get; set; }   
        public List<OfertaScrapedDto> Ofertas { get; set; } = new();
    }
}
