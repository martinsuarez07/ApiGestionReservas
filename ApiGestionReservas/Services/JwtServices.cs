using DTOs.DataTransferObject;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ApiGestionReservas.Services
{
    public class JwtService
    {
        private IConfiguration _configuration;

        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerarToken(DTOUsuarioLogueado usuario)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier,
                    usuario.Id.ToString()),

                new Claim(ClaimTypes.Name,
                    usuario.Nombre),

                new Claim(ClaimTypes.Email,
                    usuario.Email),

                new Claim(ClaimTypes.Role,
                    usuario.Rol.ToString())
            };

            var clave = new SymmetricSecurityKey(
                Convert.FromBase64String(
                    _configuration["Jwt:Key"]!
                )
            );

            var credenciales = new SigningCredentials(
                clave,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    _configuration.GetValue<int>(
                        "Jwt:ExpirationMinutes")
                ),
                signingCredentials: credenciales
            );

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}