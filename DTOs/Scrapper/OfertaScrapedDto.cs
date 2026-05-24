namespace Uproyecto.DTOs.Scrapper
{
    public class OfertaScrapedDto
    {
        public string Id { get; set; } = string.Empty;
        public string NombreEmpresa { get; set; } = string.Empty;  
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string? Requisitos { get; set; }
        public decimal? SalarioMin { get; set; }
        public decimal? SalarioMax { get; set; }
        public string Ubicacion { get; set; } = string.Empty;
        public string? UrlOriginal { get; set; }                  
        public DateTime FechaPublicacion { get; set; }
        public DateTime? FechaExpiracion { get; set; }
    }
}
