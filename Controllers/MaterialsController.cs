using BulkSupplyChain.DTOs;
using BulkSupplyChain.Services;
using Microsoft.AspNetCore.Mvc;

namespace BulkSupplyChain.Controllers
{
    [ApiController]
    [Route("api/materials")]
    public class MaterialsController : ControllerBase
    {
        private readonly MaterialService _service;
        public MaterialsController(MaterialService s) { _service = s; }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _service.GetAll());

        [HttpPost]
        public async Task<IActionResult> Add(MaterialDto dto)
        {
            await _service.Add(dto);
            return Ok("Material Added");
        }
    }
}
