using Domain.Models;
using Web.Dtos;

namespace Web.Converters;

public class TicketDtoConverter
{
    public Ticket ToDomain(TicketRequestDto dto, Guid? id = null)
    {
        return new Ticket(
            id ?? Guid.NewGuid(),
            dto.SessionSeatId,
            dto.SessionId,
            dto.Price,
            dto.Status);
    }

    public TicketResponseDto ToResponseDto(Ticket ticket)
    {
        return new TicketResponseDto
        {
            Id = ticket.Id,
            SessionSeatId = ticket.SessionSeatId,
            SessionId = ticket.SessionId,
            Price = ticket.Price,
            Status = ticket.Status
        };
    }
}
