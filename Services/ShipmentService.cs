using Dapper;
using Microsoft.Data.SqlClient;

namespace BulkSupplyChain.Services
{
    public class ShipmentService
    {
        private readonly IConfiguration _config;
        public ShipmentService(IConfiguration c) { _config = c; }

        private SqlConnection Conn() => new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        public async Task<object?> Get(int orderId)
        {
            using var c = Conn();
            return await c.QueryFirstOrDefaultAsync(
                "SELECT * FROM Shipments WHERE OrderId=@OrderId",
                new { OrderId = orderId });
        }
    }
}
