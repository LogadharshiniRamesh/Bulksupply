using BulkSupplyChain.DTOs;
using BulkSupplyChain.Models;
using BulkSupplyChain.Services;
using Microsoft.AspNetCore.Mvc;

namespace BulkSupplyChain.Controllers

{
    [ApiController]
    [Route("api/auth")]
    public class AuthController: ControllerBase
    {
        private readonly AuthService _service;
        public AuthController(AuthService s) { _service = s; }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
            => Ok(await _service.Register(dto));

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var u = await _service.Login(dto);
            if (u == null)
                return Unauthorized("Invalid credentials");

            return Ok(u);
        }
    }
}
