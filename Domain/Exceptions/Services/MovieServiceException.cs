namespace Domain.Exceptions;

public class MovieServiceException : Exception
{
    public MovieServiceException(string message) : base(message) { }
    public MovieServiceException(string message, Exception inner) : base(message, inner) { }
}