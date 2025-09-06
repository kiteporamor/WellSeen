namespace Domain.Exceptions;

public class CinemaRepositoryException : RepositoryException
{
    public CinemaRepositoryException(string message) : base(message) { }
    public CinemaRepositoryException(string message, Exception innerException) : base(message, innerException) { }
}