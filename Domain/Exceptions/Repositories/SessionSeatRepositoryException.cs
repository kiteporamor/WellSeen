namespace Domain.Exceptions;

public class SessionSeatRepositoryException : RepositoryException
{
    public SessionSeatRepositoryException(string message) : base(message) { }
    public SessionSeatRepositoryException(string message, Exception innerException) : base(message, innerException) { }
}