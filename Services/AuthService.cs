using Uproyecto.DTOs.Auth;
using Uproyecto.Helpers;
using Uproyecto.Models;
using Uproyecto.Repositories;
using Uproyecto.Services.Interfaces;

namespace Uproyecto.Services
{
    public class AuthService: IAuthService
    {
        private readonly IUserRepository _repo;
        private readonly JwtHelper _jwt;

        public AuthService(IUserRepository repo, JwtHelper jwt)
        {
            _repo = repo;
            _jwt = jwt;
        }
                        
        public async Task<AuthResponseDto?> LoginAsync (LoginRequestDto request)
        {
            var user = await _repo.GetByEmailAsync(request.Email);
            if (user == null)
                return null;

            if (user.Password_hash != request.Password)
                return null;

            var token = _jwt.GenerateToken(user);

            return new AuthResponseDto
            {
                Token = token,
                Email = user.Email
            };

        }

        public async Task<AuthResponseDto?> RegisterAsync(RegisterResponseDto request)
        {
          
            var existing = await _repo.GetByEmailAsync(request.Email);
            if (existing != null)
                return null;  

            var user = new User
            {
                Email = request.Email,
                Password_hash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Tipo_usuario = request.Tipo_usuario,
                Id_egresado = request.Id_egresado,
                Id_empresa = request.Id_empresa,
                Fecha_actualizacion = DateTime.UtcNow,
                Soft_delete = false
            };

            var created = await _repo.CreateAsync(user);
            var token = _jwt.GenerateToken(created);

            return new AuthResponseDto
            {
                Token = token,
                Email = created.Email
            };
        }
    }
}
