namespace Paschoalotto.Debts.Application.UseCases.Auth;

public record LoginResponse(string AccessToken, int ExpiresIn);
