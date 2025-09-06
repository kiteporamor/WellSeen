namespace Domain.Exceptions;

public class SessionServiceException : Exception
{
    public SessionServiceException(string message) : base(message) { }
    public SessionServiceException(string message, Exception inner) : base(message, inner) { }
}