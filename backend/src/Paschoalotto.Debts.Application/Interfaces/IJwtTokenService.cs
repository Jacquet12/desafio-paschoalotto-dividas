namespace Paschoalotto.Debts.Application.Interfaces;

public interface IJwtTokenService
{
    (string Token, int ExpiresInSeconds) GenerateToken(string username);
    bool ValidateCredentials(string username, string password);
}
