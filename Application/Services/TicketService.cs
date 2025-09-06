using Domain.Models;
using Domain.Interfaces.Services;
using Domain.Interfaces.Repositories;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Domain.Enums;

namespace Application.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;
    private readonly ILogger<TicketService> _logger;

    public TicketService(
        ITicketRepository ticketRepository,
        ILogger<TicketService> logger)
    {
        _ticketRepository = ticketRepository;
        _logger = logger;
    }

    public async Task<Ticket> AddTicketAsync(Ticket ticket)
    {
        try
        {
            ValidateTicket(ticket);

            var createdTicket = await _ticketRepository.AddAsync(ticket);
            _logger.LogInformation("Ticket with ID {TicketId} created successfully", createdTicket.Id);
            return createdTicket;
        }
        catch (TicketServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating ticket");
            throw new TicketServiceException("Failed to create ticket", ex);
        }
    }

    public async Task<Ticket?> GetTicketByIdAsync(Guid id)
    {
        try
        {
            var ticket = await _ticketRepository.GetByIdAsync(id);
            if (ticket == null)
            {
                throw new TicketServiceException($"Ticket with ID {id} not found");
            }
            return ticket;
        }
        catch (TicketServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting ticket by ID {TicketId}", id);
            throw new TicketServiceException($"Failed to get ticket with ID {id}", ex);
        }
    }
    
    public async Task<Ticket?> GetTicketBySessionSeatIdAsync(Guid sessionSeat)
    {
        try
        {
            var ticket = await _ticketRepository.GetBySessionSeatIdAsync(sessionSeat);
            if (ticket == null)
            {
                throw new TicketServiceException($"Ticket with sessionSeat {sessionSeat} not found");
            }
            return ticket;
        }
        catch (TicketServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting ticket by sessionSeat {sessionSeat}", sessionSeat);
            throw new TicketServiceException($"Failed to get ticket with sessionSeat {sessionSeat}", ex);
        }
    }

    public async Task<IEnumerable<Ticket>> GetTicketsBySessionIdAsync(Guid sessionId)
    {
        try
        {
            var tickets = await _ticketRepository.GetBySessionIdAsync(sessionId);
            _logger.LogTrace("Retrieved {Count} tickets for session {SessionId}", tickets.Count(), sessionId);
            return tickets;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting tickets for session {SessionId}", sessionId);
            throw new TicketServiceException($"Failed to get tickets for session {sessionId}", ex);
        }
    }

    public async Task<IEnumerable<Ticket>> GetTicketsByUserIdAsync(Guid userId)
    {
        try
        {
            var tickets = await _ticketRepository.GetByUserIdAsync(userId);
            _logger.LogTrace("Retrieved {Count} tickets for user {UserId}", tickets.Count(), userId);
            return tickets;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting tickets for user {UserId}", userId);
            throw new TicketServiceException($"Failed to get tickets for user {userId}", ex);
        }
    }

    public async Task<Ticket> UpdateTicketAsync(Ticket ticket)
    {
        try
        {
            var existingTicket = await _ticketRepository.GetByIdAsync(ticket.Id);
            if (existingTicket == null)
            {
                throw new TicketServiceException($"Ticket with ID {ticket.Id} not found");
            }

            ValidateTicket(ticket);

            var updatedTicket = await _ticketRepository.UpdateAsync(ticket);
            _logger.LogInformation("Ticket with ID {TicketId} updated successfully", ticket.Id);
            return updatedTicket;
        }
        catch (TicketServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating ticket with ID {TicketId}", ticket.Id);
            throw new TicketServiceException($"Failed to update ticket with ID {ticket.Id}", ex);
        }
    }

    public async Task DeleteTicketAsync(Guid id)
    {
        try
        {
            var existingTicket = await _ticketRepository.GetByIdAsync(id);
            if (existingTicket == null)
            {
                throw new TicketServiceException($"Ticket with ID {id} not found");
            }

            await _ticketRepository.RemoveAsync(id);
            _logger.LogInformation("Ticket with ID {TicketId} deleted successfully", id);
        }
        catch (TicketServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting ticket with ID {TicketId}", id);
            throw new TicketServiceException($"Failed to delete ticket with ID {id}", ex);
        }
    }

    private void ValidateTicket(Ticket ticket)
    {
        if (ticket.Price <= 0)
            throw new TicketServiceException("Price must be positive");

        if (ticket.Status != TicketStatusEnum.Free && ticket.Status != TicketStatusEnum.Booked)
            throw new TicketServiceException("Invalid ticket status");
    }
}
