using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using SafeVault.Api.Data;
using SafeVault.Api.Models;
using SafeVault.Api.Security;

namespace SafeVault.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly SafeVaultRepository _repository;
    private readonly PasswordService _passwordService;
    private readonly JwtTokenService _tokenService;

    public AuthController(
        SafeVaultRepository repository,
        PasswordService passwordService,
        JwtTokenService tokenService)
    {
        _repository = repository;
        _passwordService = passwordService;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var user = new SafeVaultUser
        {
            Username = request.Username.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = _passwordService.HashPassword(request.Password),
            Role = "User"
        };

        try
        {
            user.Id = await _repository.CreateUserAsync(user);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            return Conflict(new { message = "Username or email already exists." });
        }

        return Created(
            "/api/auth/login",
            new { user.Id, user.Username, user.Email }
        );
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var user = await _repository.GetUserByUsernameAsync(request.Username.Trim());

        if (user is null ||
            !_passwordService.VerifyPassword(request.Password, user.PasswordHash))
        {
            return Unauthorized(new { message = "Invalid credentials." });
        }

        return Ok(new { token = _tokenService.CreateToken(user) });
    }
}
