namespace Uproyecto.DTOs.Empresa
{
    public class EmpresaCreate
    {
        public string Nombre { get; set; } = null!;

        public string? Sector { get; set; }

        public string? Direccion { get; set; }

        public string? Contacto_nombre { get; set; }

        public string? Email { get; set; }

        public string? Telefono { get; set; }

        public string? Sitio_web { get; set; }
    }
}
