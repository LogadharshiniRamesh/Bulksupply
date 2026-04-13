using BulkSupplyChain.DTOs;
using Dapper;
using Microsoft.Data.SqlClient;

namespace BulkSupplyChain.Services
{
    public class OrderService
    {
        private readonly IConfiguration _config;

        public OrderService(IConfiguration config)
        {
            _config = config;
        }

        private SqlConnection Conn()
        {
            return new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        }

        
        public async Task Place(OrderDto dto)
        {
            using var c = Conn();

            string query = @"INSERT INTO Orders (UserId, MaterialId, Quantity, Status)
                         VALUES (@UserId, @MaterialId, @Quantity, 'Pending')";

            await c.ExecuteAsync(query, dto);
        }

      
        public async Task<object?> Get(int id)
        {
            using var c = Conn();

            return await c.QueryFirstOrDefaultAsync(
                "SELECT * FROM Orders WHERE Id = @Id",
                new { Id = id });
        }

        public async Task UpdateStatus(int id, string status)
        {
            using var c = Conn();

            await c.ExecuteAsync(
                "UPDATE Orders SET Status = @Status WHERE Id = @Id",
                new { Id = id, Status = status });
        }
    }
}
