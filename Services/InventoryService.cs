using BulkSupplyChain.DTOs;
using Dapper;
using Microsoft.Data.SqlClient;

namespace BulkSupplyChain.Services
{
    public class InventoryService
    {
        private readonly IConfiguration _config;
        public InventoryService(IConfiguration c) { _config = c; }

        private SqlConnection Conn() => new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        public async Task<IEnumerable<object>> GetAll()
        {
            using var c = Conn();
            return await c.QueryAsync("SELECT * FROM Inventory");
        }

        public async Task Add(InventoryDto dto)
        {
            using var c = Conn();
            await c.ExecuteAsync(
                "INSERT INTO Inventory (MaterialId,SupplierId,Quantity,Price) VALUES (@MaterialId,@SupplierId,@Quantity,@Price)", dto);
        }
    }
}
