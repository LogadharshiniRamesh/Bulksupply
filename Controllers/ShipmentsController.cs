using BulkSupplyChain.Services;
using Microsoft.AspNetCore.Mvc;

namespace BulkSupplyChain.Controllers
{
    [ApiController]
    [Route("api/shipments")]
    public class ShipmentsController : ControllerBase
    {
        private readonly ShipmentService _service;

        public ShipmentsController(ShipmentService service)
        {
            _service = service;
        }

        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetShipment(int orderId)
        {
            var shipment = await _service.Get(orderId);
            return Ok(shipment);
        }
    }
}
