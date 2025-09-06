using MailingManager.Core.Exceptions.Repositories;

namespace Domain.Exceptions;

public class CinemaServiceException : ServiceException
{
    public CinemaServiceException(string message) : base(message) { }
    public CinemaServiceException(string message, Exception innerException) : base(message, innerException) { }
}