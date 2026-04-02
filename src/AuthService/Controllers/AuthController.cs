using AuthService.Models;
using AuthService.Services;
using Microsoft.AspNetCore.Mvc;
using Shared.Results;

namespace AuthService.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly TokenService _tokenService;

    public AuthController(TokenService tokenService)
    {
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var result = _tokenService.Authenticate(request.UserName, request.Password);

        if (result is null)
            return Unauthorized(ApiResponse<string>.Fail("Usuário ou senha inválidos."));

        return Ok(ApiResponse<LoginResponse>.Ok(result, "Login realizado com sucesso."));
    }
}
