using Dapper;
using Microsoft.Data.SqlClient;

namespace BulkSupplyChain.Services
{
    public class RecommendationService
    {
        private readonly IConfiguration _config;
        public RecommendationService(IConfiguration c) { _config = c; }

        private SqlConnection Conn() => new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        public async Task<object?> GetBest(int materialId)
        {
            using var c = Conn();
            return await c.QueryFirstOrDefaultAsync(
                "SELECT TOP 1 * FROM Inventory WHERE MaterialId=@MaterialId ORDER BY Price ASC, Quantity DESC",
                new { MaterialId = materialId });
        }
    }
}
