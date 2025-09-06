namespace Domain.Exceptions;

public class SessionRepositoryException : RepositoryException
{
    public SessionRepositoryException(string message) : base(message) { }
    public SessionRepositoryException(string message, Exception innerException) : base(message, innerException) { }
}