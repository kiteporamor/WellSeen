namespace Domain.Exceptions;

public class BookingHistoryRepositoryException : RepositoryException
{
    public BookingHistoryRepositoryException(string message) : base(message) { }
    public BookingHistoryRepositoryException(string message, Exception innerException) : base(message, innerException) { }
}