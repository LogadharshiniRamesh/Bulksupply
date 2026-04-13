using BulkSupplyChain.DTOs;
using BulkSupplyChain.Services;
using Microsoft.AspNetCore.Mvc;

namespace BulkSupplyChain.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _service;
        public OrdersController(OrderService s) { _service = s; }

        [HttpPost]
        public async Task<IActionResult> Place(OrderDto dto)
        {
            await _service.Place(dto);
            return Ok("Order Placed");
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var order = await _service.Get(id);
            return Ok(order);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromQuery] string status)
        {
            await _service.UpdateStatus(id, status);
            return Ok("Status Updated");
        }
    }
}
