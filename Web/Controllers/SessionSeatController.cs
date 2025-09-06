using Domain.Exceptions;
using Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Web.Converters;
using Web.Dtos;
using Domain.Enums;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SessionSeatController : ControllerBase
{
    private readonly ISessionSeatService _sessionSeatService;
    private readonly ILogger<SessionSeatController> _logger;
    private readonly SessionSeatDtoConverter _dtoConverter;

    public SessionSeatController(
        ISessionSeatService sessionSeatService,
        ILogger<SessionSeatController> logger,
        SessionSeatDtoConverter dtoConverter)
    {
        _sessionSeatService = sessionSeatService;
        _logger = logger;
        _dtoConverter = dtoConverter;
    }

    [HttpPost]
    [ProducesResponseType(typeof(SessionSeatResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SessionSeatResponseDto>> Create([FromBody] SessionSeatRequestDto requestDto)
    {
        try
        {
            var sessionSeat = _dtoConverter.ToDomain(requestDto);
            var createdSessionSeat = await _sessionSeatService.AddSessionSeatAsync(sessionSeat);
            return CreatedAtAction(
                nameof(GetById),
                new { id = createdSessionSeat.Id },
                _dtoConverter.ToResponseDto(createdSessionSeat));
        }
        catch (SessionSeatServiceException ex)
        {
            _logger.LogWarning(ex, "Error creating session seat");
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating session seat");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(SessionSeatResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SessionSeatResponseDto>> GetById(Guid id)
    {
        try
        {
            var sessionSeat = await _sessionSeatService.GetSessionSeatByIdAsync(id);
            return Ok(_dtoConverter.ToResponseDto(sessionSeat));
        }
        catch (SessionSeatServiceException ex)
        {
            _logger.LogWarning(ex, "Session seat not found by ID {Id}", id);
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting session seat by ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("session/{sessionId}")]
    [ProducesResponseType(typeof(IEnumerable<SessionSeatResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<SessionSeatResponseDto>>> GetBySessionId(Guid sessionId)
    {
        try
        {
            var sessionSeats = await _sessionSeatService.GetSessionSeatsBySessionIdAsync(sessionId);
            return Ok(sessionSeats.Select(_dtoConverter.ToResponseDto));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting session seats for session {SessionId}", sessionId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("seat/{seatId}")]
    [ProducesResponseType(typeof(IEnumerable<SessionSeatResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<SessionSeatResponseDto>>> GetBySeatId(Guid seatId)
    {
        try
        {
            var sessionSeats = await _sessionSeatService.GetSessionSeatsBySeatIdAsync(seatId);
            return Ok(sessionSeats.Select(_dtoConverter.ToResponseDto));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting session seats for seat {SeatId}", seatId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPatch("{id}/status")]
    [ProducesResponseType(typeof(SessionSeatResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SessionSeatResponseDto>> UpdateStatus(
        Guid id, 
        [FromBody] UpdateSessionSeatStatusDto statusDto)
    {
        try
        {
            var updatedSessionSeat = await _sessionSeatService.UpdateSessionSeatStatusAsync(id, statusDto.Status);
            return Ok(_dtoConverter.ToResponseDto(updatedSessionSeat));
        }
        catch (SessionSeatServiceException ex)
        {
            _logger.LogWarning(ex, "Error updating session seat status with ID {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating session seat status with ID {Id}", id);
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
            await _sessionSeatService.DeleteSessionSeatAsync(id);
            return NoContent();
        }
        catch (SessionSeatServiceException ex)
        {
            _logger.LogWarning(ex, "Session seat not found for deletion with ID {Id}", id);
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting session seat with ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }
}
