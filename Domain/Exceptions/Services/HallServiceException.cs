namespace Domain.Exceptions;

public class HallServiceException : Exception
{
    public HallServiceException(string message) : base(message) { }
    public HallServiceException(string message, Exception inner) : base(message, inner) { }
}