using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Uproyecto.Models
{
    [Table("usuarios")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id_usuario { get; set; }
        public required string Email { get; set; }
        public required string Password_hash { get; set; }
        public required string Tipo_usuario { get; set; }    
        public int? Id_egresado { get; set; }
        public int? Id_empresa { get; set; }
        public DateTime Fecha_actualizacion { get; set; }
        public bool Soft_delete { get; set; }

    }
}
