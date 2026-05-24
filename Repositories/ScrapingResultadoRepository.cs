using Dapper;
using Microsoft.Data.SqlClient;
using Uproyecto.Controllers;
using Uproyecto.DTOs.Scrapper;

namespace Uproyecto.Repositories
{
    public class ScrapingResultadoRepository : IScrapingResultadoRepository
    {
        private readonly string _connectionString;
        private readonly ILogger<ScrapingController> _logger;

        public ScrapingResultadoRepository(IConfiguration configuration, ILogger<ScrapingController> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
            _logger = logger;
        }

        public async Task InsertarOfertaAsync(int idFuenteScraping, OfertaScrapedDto oferta)
        {
            using var connection = new SqlConnection(_connectionString);

            var parametros = new
            {
                HashId = oferta.Id,
                IdFuenteScraping = idFuenteScraping,
                NombreEmpresa = oferta.NombreEmpresa,
                Titulo = oferta.Titulo,
                Descripcion = oferta.Descripcion,
                Requisitos = oferta.Requisitos,
                SalarioMin = oferta.SalarioMin,
                SalarioMax = oferta.SalarioMax,
                Ubicacion = oferta.Ubicacion,
                UrlOriginal = oferta.UrlOriginal,
                FechaPublicacion = oferta.FechaPublicacion,
                FechaExpiracion = oferta.FechaExpiracion
            };

            try
            {
                await connection.ExecuteAsync(
                    "sp_insertar_oferta_scraping",
                    parametros,
                    commandType: System.Data.CommandType.StoredProcedure
                );
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "❌ Error SQL insertando oferta: {Titulo} | {HashId}", oferta.Titulo, oferta.Id);
                throw; 
            }
        }
    }
}