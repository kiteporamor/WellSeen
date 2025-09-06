using MailingManager.Core.Exceptions.Repositories;

namespace Domain.Exceptions;

public class AdminServiceException : ServiceException
{
    public AdminServiceException(string message) : base(message) { }
    public AdminServiceException(string message, Exception innerException) : base(message, innerException) { }
}