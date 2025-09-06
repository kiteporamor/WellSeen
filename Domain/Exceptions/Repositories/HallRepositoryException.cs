namespace Domain.Exceptions;

public class HallRepositoryException : RepositoryException
{
    public HallRepositoryException(string message) : base(message) { }
    public HallRepositoryException(string message, Exception innerException) : base(message, innerException) { }
}