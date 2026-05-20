using Microsoft.AspNetCore.Mvc;

namespace IdenetityService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.UserName) || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest("Username and password are required.");
            }
            var token = GenerateToken();

            return Ok(new { token });
        }
        private string GenerateToken()
        {
            return Guid.NewGuid().ToString();
        }
    }
}
