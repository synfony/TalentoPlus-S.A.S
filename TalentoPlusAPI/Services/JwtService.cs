using Microsoft.Extensions.Configuration; // Added for IConfiguration
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TalentoPlusAPI.Models;
using System;

namespace TalentoPlusAPI.Services
{
    public class JwtService // Changed to non-static class
    {
        private readonly string _secret;

        public JwtService(IConfiguration configuration) // Inject IConfiguration
        {
            _secret = configuration["Jwt:Key"] ?? 
                      throw new InvalidOperationException("JWT Secret Key not found in configuration.");
        }

        public string GenerarToken(Empleado empleado)
        {
            var key = Encoding.ASCII.GetBytes(_secret);
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim("id", empleado.Id.ToString()),
                    new Claim("correo", empleado.Correo)
                }),
                Expires = DateTime.UtcNow.AddHours(4),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
