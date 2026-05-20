using Paschoalotto.Debts.Application.Interfaces;

namespace Paschoalotto.Debts.Application.UseCases.Auth;

public class LoginHandler : ILoginHandler
{
    private readonly IJwtTokenService _jwtTokenService;

    public LoginHandler(IJwtTokenService jwtTokenService) =>
        _jwtTokenService = jwtTokenService;

    public LoginResponse? Handle(LoginRequest request)
    {
        if (!_jwtTokenService.ValidateCredentials(request.Username, request.Password))
            return null;

        var (token, expiresIn) = _jwtTokenService.GenerateToken(request.Username);
        return new LoginResponse(token, expiresIn);
    }
}
