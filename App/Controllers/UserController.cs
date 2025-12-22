using App.Dto;
using App.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace App.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController(IUserService userService) : ControllerBase
{
    [HttpPost("Login")]
    [EnableRateLimiting("IpPolicy")]
    public async Task<IActionResult> Login(LoginDto request)
    {
        var response = await userService.Login(request);

        return Ok(response);
    }

    [HttpPost("Register")]
    [EnableRateLimiting("IpPolicy")]
    public async Task<IActionResult> Register(CreateUserDto request)
    {
        var response = await userService.Register(request);

        return BadRequest(response);
    }
}