namespace Domain.Exceptions;

public class PermissionDeniedRepositoryException : RepositoryException
{
    public PermissionDeniedRepositoryException(string message) : base(message) { }
    public PermissionDeniedRepositoryException(string message, Exception innerException) : base(message, innerException) { }
}