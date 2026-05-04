using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;
    public AuthController(IAuthService service)
    {
        _service = service;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest login)
    {
        var result = await _service.LoginAsync(login.Username, login.Password);
        if(!result.Success) return BadRequest(result.Message);
        return Ok(result);
    }
}

