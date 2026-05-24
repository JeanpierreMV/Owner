using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Uproyecto.Models
{
    [Table("empresas")]
    public class Empresa
    {       
       
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int Id_empresa { get; set; }
            public string Nombre { get; set; } = null!;

            public string? Sector { get; set; }

            public string? Direccion { get; set; }

            public string? Contacto_nombre { get; set; }

            public string? Email { get; set; }

            public string? Telefono { get; set; }

            public string? Sitio_web { get; set; }

            public bool Es_registrada { get; set; } = false;

            public DateTime? Fecha_actualizacion { get; set; }
            public bool Soft_delete { get; set; } = false;
    }
}