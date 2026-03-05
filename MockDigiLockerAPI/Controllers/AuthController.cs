using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MockDigiLockerAPI.DTOs;
using MockDigiLockerAPI.Interfaces;

namespace MockDigiLockerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;
        public AuthController(IAuthService authService)
        {
            _service=authService;
        }
        [HttpPost("token")]
        public async Task<IActionResult> GetToken(LoginRequestDTO loginRequestDTO)
        {
            var client= await _service.ValidateClient(loginRequestDTO);
            var token = _service.GenerateToken(client);
            return Ok(new
            {
                access_token= token,
                expires_in = "1 hour"
            });
        }

    }
}
