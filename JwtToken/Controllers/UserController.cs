using JwtToken.Dtos;
using JwtToken.Entities;
using JwtToken.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JwtToken.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(UserService service) : ControllerBase
    {
        private readonly UserService _service = service;

        [HttpPost("add")]
        public async Task<IActionResult> AddNewUser(UserDto dto)
        {
            await _service.AddUser(dto);
            return Ok("User Saved Successfully");
        }
        // string? token;
        [HttpPost("login")]
        public async Task<IActionResult> VerifyUser(LoginDto dto)
        {
            var result = await _service.VerifyUser(dto)!;
            return Ok(result);
        }
    }
}
