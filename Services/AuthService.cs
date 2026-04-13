using BulkSupplyChain.DTOs;
using BulkSupplyChain.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace BulkSupplyChain.Services
{
    public class AuthService
    {
        private readonly IConfiguration _config;
        public AuthService(IConfiguration config) { _config = config; }

        private SqlConnection Conn() => new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        public async Task<string> Register(RegisterDto dto)
        {
            using var c = Conn();
            var hash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            await c.ExecuteAsync(
                "INSERT INTO Users (Name,Email,PasswordHash,Role) VALUES (@Name,@Email,@PasswordHash,@Role)",
                new { dto.Name, dto.Email, PasswordHash = hash, dto.Role });

            return "Registered";
        }

        public async Task<User?> Login(LoginDto dto)
        {
            using var c = Conn();
            var user = await c.QueryFirstOrDefaultAsync<User>(
                "SELECT * FROM Users WHERE Email=@Email",
                new { dto.Email });

            if (user == null) return null;
            return BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash) ? user : null;
        }
    }
}