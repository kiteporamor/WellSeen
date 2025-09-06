namespace Domain.Exceptions;

public class BookingRepositoryException : RepositoryException
{
    public BookingRepositoryException(string message) : base(message) { }
    public BookingRepositoryException(string message, Exception innerException) : base(message, innerException) { }
}