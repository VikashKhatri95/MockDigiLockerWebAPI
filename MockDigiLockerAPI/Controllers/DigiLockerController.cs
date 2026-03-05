using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MockDigiLockerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DigiLockerController : ControllerBase
    {
        private readonly IDigiLockerService _service;

        public DigiLockerController(IDigiLockerService service)
        {
            _service = service;
        }

        //  Only valid token can access
        [Authorize]
        [HttpGet("get-document")]
        public async Task<IActionResult> GetDocument()
        {
            try
            {
                var result = await _service.GetDocumentAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
