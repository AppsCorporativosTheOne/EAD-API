namespace THEONEEAD.Application.Common.Exceptions;

public sealed class AuthenticationFailureException : Exception
{
    public AuthenticationFailureException(string message) : base(message)
    {
    }
}
