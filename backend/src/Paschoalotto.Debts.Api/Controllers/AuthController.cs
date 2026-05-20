using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Paschoalotto.Debts.Application.Interfaces;
using Paschoalotto.Debts.Application.UseCases.Auth;

namespace Paschoalotto.Debts.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly ILoginHandler _handler;

    public AuthController(ILoginHandler handler) => _handler = handler;

    [HttpPost("login")]
    [AllowAnonymous]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var result = _handler.Handle(request);
        if (result is null)
            return Unauthorized(new { message = "Credenciais inválidas." });

        return Ok(result);
    }
}
