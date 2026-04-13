using BulkSupplyChain.Services;
using Microsoft.AspNetCore.Mvc;

namespace BulkSupplyChain.Controllers
{
    [ApiController]
    [Route("api/recommendations")]
    public class RecommendationsController : ControllerBase
    {
        private readonly RecommendationService _service;

        public RecommendationsController(RecommendationService service)
        {
            _service = service;
        }

        [HttpGet("{materialId}")]
        public async Task<IActionResult> GetBestSupplier(int materialId)
        {
            var result = await _service.GetBest(materialId);
            return Ok(result);
        }
    }
}
