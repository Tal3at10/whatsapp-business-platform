using Microsoft.AspNetCore.Mvc;
using WhatsApp.Application.DTOs;
using WhatsApp.Application.Interfaces;

namespace WhatsApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _authService.LoginAsync(loginDto);

        if (result == null)
            return Unauthorized(new { message = "بيانات الدخول غير صحيحة" });

        return Ok(result);
    }
}
