namespace Uproyecto.DTOs.Egresado
{
    public class EgresadoCreate
    {
        public int Id_carrera { get; set; }
        public required string Nombre { get; set; } 
        public required string Apellido { get; set; }
        public required string Email { get; set; }   
        public string? Telefono { get; set; }   
        public int Anio_egreso { get; set; }    

    }
}
