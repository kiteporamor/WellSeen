using MailingManager.Core.Exceptions.Repositories;

namespace Domain.Exceptions;

public class BookingServiceException : ServiceException
{
    public BookingServiceException(string message) : base(message) { }
    public BookingServiceException(string message, Exception innerException) : base(message, innerException) { }
}