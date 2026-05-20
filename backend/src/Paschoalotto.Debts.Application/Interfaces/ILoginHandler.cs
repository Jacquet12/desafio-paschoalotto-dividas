using Paschoalotto.Debts.Application.UseCases.Auth;

namespace Paschoalotto.Debts.Application.Interfaces;

public interface ILoginHandler
{
    LoginResponse? Handle(LoginRequest request);
}
