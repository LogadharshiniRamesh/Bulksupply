using BulkSupplyChain.DTOs;
using Dapper;
using Microsoft.Data.SqlClient;

namespace BulkSupplyChain.Services
{
    public class SupplierService
    {
        private readonly IConfiguration _config;
        public SupplierService(IConfiguration c) { _config = c; }

        private SqlConnection Conn() => new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        public async Task<IEnumerable<object>> GetAll()
        {
            using var c = Conn();
            return await c.QueryAsync("SELECT * FROM Suppliers");
        }

        public async Task Add(SupplierDto dto)
        {
            using var c = Conn();
            await c.ExecuteAsync("INSERT INTO Suppliers (Name) VALUES (@Name)", dto);
        }
    }
}
