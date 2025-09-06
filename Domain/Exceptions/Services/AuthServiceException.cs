using MailingManager.Core.Exceptions.Repositories;

namespace Domain.Exceptions;

public class AuthServiceException : ServiceException
{
    public AuthServiceException(string message) : base(message) { }
    public AuthServiceException(string message, Exception innerException) : base(message, innerException) { }
}