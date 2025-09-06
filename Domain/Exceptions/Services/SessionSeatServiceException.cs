using MailingManager.Core.Exceptions.Repositories;

namespace Domain.Exceptions;

public class SessionSeatServiceException : ServiceException
{
    public SessionSeatServiceException(string message) : base(message) { }
    public SessionSeatServiceException(string message, Exception innerException) : base(message, innerException) { }
}