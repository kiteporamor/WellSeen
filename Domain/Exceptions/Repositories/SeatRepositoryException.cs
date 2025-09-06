namespace Domain.Exceptions;

public class SeatRepositoryException : RepositoryException
{
    public SeatRepositoryException(string message) : base(message) { }
    public SeatRepositoryException(string message, Exception innerException) : base(message, innerException) { }
}