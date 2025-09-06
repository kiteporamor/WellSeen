namespace Domain.Exceptions;

public class SeatNotAvailableException : RepositoryException
{
    public SeatNotAvailableException(string message) : base(message) { }
    public SeatNotAvailableException(string message, Exception innerException) : base(message, innerException) { }
}