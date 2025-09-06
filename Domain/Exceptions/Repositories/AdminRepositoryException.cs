namespace Domain.Exceptions;

public class AdminRepositoryException : RepositoryException
{
    public AdminRepositoryException(string message) : base(message) { }
    public AdminRepositoryException(string message, Exception innerException) : base(message, innerException) { }
}