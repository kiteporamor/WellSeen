using MailingManager.Core.Exceptions.Repositories;

namespace Domain.Exceptions;

public class BookingHistoryServiceException : ServiceException
{
    public BookingHistoryServiceException(string message) : base(message) { }
    public BookingHistoryServiceException(string message, Exception innerException) : base(message, innerException) { }
}