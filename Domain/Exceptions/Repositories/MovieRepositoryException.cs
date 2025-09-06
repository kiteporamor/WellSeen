namespace Domain.Exceptions;

public class MovieRepositoryException : RepositoryException
{
    public MovieRepositoryException(string message) : base(message) { }
    public MovieRepositoryException(string message, Exception innerException) : base(message, innerException) { }
}