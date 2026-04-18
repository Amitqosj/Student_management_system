using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using StudentManagement.API.Models;
using StudentManagement.API.Options;
using StudentManagement.API.Services;

namespace StudentManagement.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly JwtOptions _jwtOptions;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthController(IOptions<JwtOptions> jwtOptions, IJwtTokenService jwtTokenService)
    {
        _jwtOptions = jwtOptions.Value;
        _jwtTokenService = jwtTokenService;
    }

    /// <summary>Issues a JWT. Call with an empty body (no JSON required).</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public ActionResult<TokenResponse> Login()
    {
        if (string.IsNullOrWhiteSpace(_jwtOptions.SecretKey))
            return Problem(detail: "Jwt:SecretKey is not configured.", statusCode: StatusCodes.Status500InternalServerError);

        var token = _jwtTokenService.CreateToken("user");
        return Ok(new TokenResponse(token));
    }
}
