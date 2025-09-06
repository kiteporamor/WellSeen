using DataAccess.Models;
using Domain.Models;

namespace DataAccess.Converters;

public static class TicketConverter
{
    public static TicketDb ToDb(this Ticket ticket) => new(
        ticket.Id,
        ticket.SessionSeatId,
        ticket.SessionId,
        ticket.Price,
        ticket.Status
    );

    public static Ticket ToDomain(this TicketDb ticketDb) => new()
    {
        Id = ticketDb.Id,
        SessionSeatId = ticketDb.SessionSeatId,
        SessionId = ticketDb.SessionId,
        Price = ticketDb.Price,
        Status = ticketDb.Status
    };
}