using Domain.Exceptions;
using Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Web.Converters;
using Web.Dtos;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class HallController : ControllerBase
{
    private readonly IHallService _hallService;
    private readonly ILogger<HallController> _logger;
    private readonly HallDtoConverter _dtoConverter;

    public HallController(
        IHallService hallService,
        ILogger<HallController> logger,
        HallDtoConverter dtoConverter)
    {
        _hallService = hallService;
        _logger = logger;
        _dtoConverter = dtoConverter;
    }

    [HttpPost]
    [ProducesResponseType(typeof(HallResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<HallResponseDto>> Create([FromBody] HallRequestDto requestDto)
    {
        try
        {
            var hall = _dtoConverter.ToDomain(requestDto);
            var createdHall = await _hallService.AddHallAsync(hall);
            return CreatedAtAction(
                nameof(GetById),
                new { id = createdHall.Id },
                _dtoConverter.ToResponseDto(createdHall));
        }
        catch (HallServiceException ex)
        {
            _logger.LogWarning(ex, "Error creating hall");
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating hall");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(HallResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<HallResponseDto>> GetById(Guid id)
    {
        try
        {
            var hall = await _hallService.GetHallByIdAsync(id);
            return Ok(_dtoConverter.ToResponseDto(hall));
        }
        catch (HallServiceException ex)
        {
            _logger.LogWarning(ex, "Hall not found by ID {Id}", id);
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting hall by ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("cinema/{cinemaId}")]
    [ProducesResponseType(typeof(IEnumerable<HallResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<HallResponseDto>>> GetByCinemaId(Guid cinemaId)
    {
        try
        {
            var halls = await _hallService.GetHallsByCinemaIdAsync(cinemaId);
            return Ok(halls.Select(_dtoConverter.ToResponseDto));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting halls for cinema {CinemaId}", cinemaId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("all")]
    [ProducesResponseType(typeof(IEnumerable<HallResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<HallResponseDto>>> GetAll()
    {
        try
        {
            var halls = await _hallService.GetAllHallsAsync();
            return Ok(halls.Select(_dtoConverter.ToResponseDto));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all halls");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(HallResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<HallResponseDto>> Update(Guid id, [FromBody] HallRequestDto requestDto)
    {
        try
        {
            var hall = _dtoConverter.ToDomain(requestDto, id);
            var updatedHall = await _hallService.UpdateHallAsync(hall);
            return Ok(_dtoConverter.ToResponseDto(updatedHall));
        }
        catch (HallServiceException ex)
        {
            _logger.LogWarning(ex, "Error updating hall with ID {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating hall with ID {Id}", id);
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
            await _hallService.DeleteHallAsync(id);
            return NoContent();
        }
        catch (HallServiceException ex)
        {
            _logger.LogWarning(ex, "Hall not found for deletion with ID {Id}", id);
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting hall with ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }
}
