namespace Domain.Exceptions;

public class SeatServiceException : Exception
{
    public SeatServiceException(string message) : base(message) { }
    public SeatServiceException(string message, Exception inner) : base(message, inner) { }
}