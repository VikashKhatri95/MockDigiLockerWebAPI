using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MockDigiLockerAPI.Data;
using MockDigiLockerAPI.DTOs;
using MockDigiLockerAPI.Interfaces;
using MockDigiLockerAPI.Models;

namespace MockDigiLockerAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;
        public AuthService(AppDbContext appDbContext, IConfiguration configuration)
        {
            _context = appDbContext;
            _config = configuration;

        }
        public async Task<ApiClient> ValidateClient(LoginRequestDTO requestDTO)
        {
            var client = await _context.apiClients.FirstOrDefaultAsync(x => x.ClientId == requestDTO.ClientId
                    && x.ClientSecret == requestDTO.ClientSecret);
            if (client == null)
            {
                throw new Exception("Invalid ClientId or ClientSecret");
            }
            return client;
        }
        public string GenerateToken(ApiClient apiClient)
        {
            var claims = new[]
            {
                new Claim("clientid",apiClient.ClientId),
                new Claim("bank",apiClient.ClientName)
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
