using Domain.Exceptions;
using Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Web.Converters;
using Web.Dtos;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SeatController : ControllerBase
{
    private readonly ISeatService _seatService;
    private readonly ILogger<SeatController> _logger;
    private readonly SeatDtoConverter _dtoConverter;

    public SeatController(
        ISeatService seatService,
        ILogger<SeatController> logger,
        SeatDtoConverter dtoConverter)
    {
        _seatService = seatService;
        _logger = logger;
        _dtoConverter = dtoConverter;
    }

    [HttpPost]
    [ProducesResponseType(typeof(SeatResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SeatResponseDto>> Create([FromBody] SeatRequestDto requestDto)
    {
        try
        {
            var seat = _dtoConverter.ToDomain(requestDto);
            var createdSeat = await _seatService.AddSeatAsync(seat);
            return CreatedAtAction(
                nameof(GetById),
                new { id = createdSeat.Id },
                _dtoConverter.ToResponseDto(createdSeat));
        }
        catch (SeatServiceException ex)
        {
            _logger.LogWarning(ex, "Error creating seat");
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating seat");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(SeatResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SeatResponseDto>> GetById(Guid id)
    {
        try
        {
            var seat = await _seatService.GetSeatByIdAsync(id);
            return Ok(_dtoConverter.ToResponseDto(seat));
        }
        catch (SeatServiceException ex)
        {
            _logger.LogWarning(ex, "Seat not found by ID {Id}", id);
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting seat by ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("hall/{hallId}")]
    [ProducesResponseType(typeof(IEnumerable<SeatResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<SeatResponseDto>>> GetByHallId(Guid hallId)
    {
        try
        {
            var seats = await _seatService.GetSeatsByHallIdAsync(hallId);
            return Ok(seats.Select(_dtoConverter.ToResponseDto));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting seats for hall {HallId}", hallId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("all")]
    [ProducesResponseType(typeof(IEnumerable<SeatResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<SeatResponseDto>>> GetAll()
    {
        try
        {
            var seats = await _seatService.GetAllSeatsAsync();
            return Ok(seats.Select(_dtoConverter.ToResponseDto));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all seats");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(SeatResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SeatResponseDto>> Update(Guid id, [FromBody] SeatRequestDto requestDto)
    {
        try
        {
            var seat = _dtoConverter.ToDomain(requestDto, id);
            var updatedSeat = await _seatService.UpdateSeatAsync(seat);
            return Ok(_dtoConverter.ToResponseDto(updatedSeat));
        }
        catch (SeatServiceException ex)
        {
            _logger.LogWarning(ex, "Error updating seat with ID {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating seat with ID {Id}", id);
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
            await _seatService.DeleteSeatAsync(id);
            return NoContent();
        }
        catch (SeatServiceException ex)
        {
            _logger.LogWarning(ex, "Seat not found for deletion with ID {Id}", id);
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting seat with ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }
}
