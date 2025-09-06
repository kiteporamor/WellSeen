namespace Domain.Exceptions;

public class TicketRepositoryException : RepositoryException
{
    public TicketRepositoryException(string message) : base(message) { }
    public TicketRepositoryException(string message, Exception innerException) : base(message, innerException) { }
}