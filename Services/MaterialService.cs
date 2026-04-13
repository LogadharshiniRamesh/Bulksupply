using BulkSupplyChain.DTOs;
using Dapper;
using Microsoft.Data.SqlClient;

namespace BulkSupplyChain.Services
{
    public class MaterialService
    {
        private readonly IConfiguration _config;
        public MaterialService(IConfiguration c) { _config = c; }

        private SqlConnection Conn() => new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        public async Task<IEnumerable<object>> GetAll()
        {
            using var c = Conn();
            return await c.QueryAsync("SELECT * FROM Materials");
        }

        public async Task Add(MaterialDto dto)
        {
            using var c = Conn();
            await c.ExecuteAsync("INSERT INTO Materials (Name) VALUES (@Name)", dto);
        }
    }
}
