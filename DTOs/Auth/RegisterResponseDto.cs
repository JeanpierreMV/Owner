namespace Uproyecto.DTOs.Auth
{
    public class RegisterResponseDto
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Tipo_usuario { get; set; } = null!;  
        public int? Id_egresado { get; set; }
        public int? Id_empresa { get; set; }
    }
}
