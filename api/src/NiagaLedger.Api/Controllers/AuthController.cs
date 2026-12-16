using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using NiagaLedger.Api.DTOs;
using NiagaLedger.Api.Services;

namespace NiagaLedger.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService service) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request, CancellationToken ct)
    {
        var response = await service.LoginAsync(request, ct);

        return response is null
            ? Problem(statusCode: 401, title: "Login gagal", detail: "Username atau password salah.")
            : response;
    }
}
