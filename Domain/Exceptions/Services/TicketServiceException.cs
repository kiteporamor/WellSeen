using MailingManager.Core.Exceptions.Repositories;

namespace Domain.Exceptions;

public class TicketServiceException : ServiceException
{
    public TicketServiceException(string message) : base(message) { }
    public TicketServiceException(string message, Exception innerException) : base(message, innerException) { }
}