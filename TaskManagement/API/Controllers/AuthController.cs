using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) => _auth = auth;

    /// <summary>Register a new user (Role: "Staff" or "Student")</summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var result = await _auth.RegisterAsync(dto);
        return result == null
            ? BadRequest(new { message = "Email already exists or invalid role. Use 'Staff' or 'Student'." })
            : Ok(result);
    }

    /// <summary>Login and receive JWT token</summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await _auth.LoginAsync(dto);
        return result == null
            ? Unauthorized(new { message = "Invalid email or password." })
            : Ok(result);
    }
}







//using TaskManagement.Application.DTOs;
//using TaskManagement.Application.Interfaces;
//using Microsoft.AspNetCore.Mvc;

//namespace TaskManagement.API.Controllers;

//[ApiController]
//[Route("api/[controller]")]
//public class AuthController : ControllerBase
//{
//    private readonly IAuthService _auth;
//    public AuthController(IAuthService auth) => _auth = auth;

//    /// <summary>Register a new user (Role: "Staff" or "Student")</summary>
//    [HttpPost("register")]
//    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
//    {
//        var result = await _auth.RegisterAsync(dto);
//        if (result == null)
//            return BadRequest(new { message = "Email already exists or invalid role. Use Staff or Student." });
//        return Ok(result);
//    }

//    /// <summary>Login and receive JWT token</summary>
//    [HttpPost("login")]
//    public async Task<IActionResult> Login([FromBody] LoginDto dto)
//    {
//        var result = await _auth.LoginAsync(dto);
//        if (result == null)
//            return Unauthorized(new { message = "Invalid email or password." });
//        return Ok(result);
//    }
//}