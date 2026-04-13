using BulkSupplyChain.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace BulkSupplyChain.Services
{
    public class UserService
    {
        private readonly IConfiguration _config;
        public UserService(IConfiguration c) { _config = c; }

        private SqlConnection Conn() => new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        public async Task<IEnumerable<User>> GetAll()
        {
            using var c = Conn();
            return await c.QueryAsync<User>("SELECT * FROM Users");
        }
    }
}
