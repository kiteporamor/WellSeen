using Domain.Exceptions;
using Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Web.Converters;
using Web.Dtos;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TicketController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly ILogger<TicketController> _logger;
    private readonly TicketDtoConverter _dtoConverter;

    public TicketController(
        ITicketService ticketService,
        ILogger<TicketController> logger,
        TicketDtoConverter dtoConverter)
    {
        _ticketService = ticketService;
        _logger = logger;
        _dtoConverter = dtoConverter;
    }

    [HttpPost]
    [ProducesResponseType(typeof(TicketResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TicketResponseDto>> Create([FromBody] TicketRequestDto requestDto)
    {
        try
        {
            var ticket = _dtoConverter.ToDomain(requestDto);
            var createdTicket = await _ticketService.AddTicketAsync(ticket);
            return CreatedAtAction(
                nameof(GetById),
                new { id = createdTicket.Id },
                _dtoConverter.ToResponseDto(createdTicket));
        }
        catch (TicketServiceException ex)
        {
            _logger.LogWarning(ex, "Error creating ticket");
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating ticket");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TicketResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TicketResponseDto>> GetById(Guid id)
    {
        try
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);
            return Ok(_dtoConverter.ToResponseDto(ticket));
        }
        catch (TicketServiceException ex)
        {
            _logger.LogWarning(ex, "Ticket not found by ID {Id}", id);
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting ticket by ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }
    
    [HttpGet("sessionSeat/{sessionSeatId}")]
    [ProducesResponseType(typeof(TicketResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TicketResponseDto>> GetBySessionSeatId(Guid sessionSeatId)
    {
        try
        {
            var ticket = await _ticketService.GetTicketBySessionSeatIdAsync(sessionSeatId);
            return Ok(_dtoConverter.ToResponseDto(ticket));
        }
        catch (TicketServiceException ex)
        {
            _logger.LogWarning(ex, "Ticket not found by sessionSeatid {sessionSeatid}", sessionSeatId);
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting ticket by sessionSeatid {sessionSeatid}", sessionSeatId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("session/{sessionId}")]
    [ProducesResponseType(typeof(IEnumerable<TicketResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<TicketResponseDto>>> GetBySessionId(Guid sessionId)
    {
        try
        {
            var tickets = await _ticketService.GetTicketsBySessionIdAsync(sessionId);
            return Ok(tickets.Select(_dtoConverter.ToResponseDto));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting tickets for session {SessionId}", sessionId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("user/{userId}")]
    [ProducesResponseType(typeof(IEnumerable<TicketResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<TicketResponseDto>>> GetByUserId(Guid userId)
    {
        try
        {
            var tickets = await _ticketService.GetTicketsByUserIdAsync(userId);
            return Ok(tickets.Select(_dtoConverter.ToResponseDto));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting tickets for user {UserId}", userId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(TicketResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TicketResponseDto>> Update(Guid id, [FromBody] TicketRequestDto requestDto)
    {
        try
        {
            var ticket = _dtoConverter.ToDomain(requestDto, id);
            var updatedTicket = await _ticketService.UpdateTicketAsync(ticket);
            return Ok(_dtoConverter.ToResponseDto(updatedTicket));
        }
        catch (TicketServiceException ex)
        {
            _logger.LogWarning(ex, "Error updating ticket with ID {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating ticket with ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _ticketService.DeleteTicketAsync(id);
            return NoContent();
        }
        catch (TicketServiceException ex)
        {
            _logger.LogWarning(ex, "Ticket not found for deletion with ID {Id}", id);
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting ticket with ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }
}
