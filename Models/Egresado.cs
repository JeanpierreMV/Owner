using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Uproyecto.Models
{
    [Table("egresados")]
    public class Egresado
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id_egresado { get; set; }

        public int Id_carrera { get; set; }

        public string Nombre { get; set; } = null!;

        public string Apellido { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string? Telefono { get; set; }

        public int Anio_egreso { get; set; }

        public DateTime? Fecha_actualizacion { get; set; }
        public bool Soft_delete { get; set; } = false;
    }
}