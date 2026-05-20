namespace Paschoalotto.Debts.Domain.Exceptions;

public class InvalidCpfException : DomainException
{
    public InvalidCpfException(string message = "CPF inválido.") : base(message)
    {
    }
}
