using Domain.Exceptions;
using Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Web.Converters;
using Web.Dtos;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CinemaController : ControllerBase
{
    private readonly ICinemaService _cinemaService;
    private readonly ILogger<CinemaController> _logger;
    private readonly CinemaDtoConverter _dtoConverter;

    public CinemaController(
        ICinemaService cinemaService,
        ILogger<CinemaController> logger,
        CinemaDtoConverter dtoConverter)
    {
        _cinemaService = cinemaService;
        _logger = logger;
        _dtoConverter = dtoConverter;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CinemaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CinemaResponseDto>> Create([FromBody] CinemaRequestDto requestDto)
    {
        try
        {
            var cinema = _dtoConverter.ToDomain(requestDto);
            var createdCinema = await _cinemaService.AddCinemaAsync(cinema);
            return CreatedAtAction(
                nameof(GetById),
                new { id = createdCinema.Id },
                _dtoConverter.ToResponseDto(createdCinema));
        }
        catch (CinemaServiceException ex)
        {
            _logger.LogWarning(ex, "Error creating cinema");
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating cinema");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(CinemaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CinemaResponseDto>> GetById(Guid id)
    {
        try
        {
            var cinema = await _cinemaService.GetCinemaByIdAsync(id);
            return Ok(_dtoConverter.ToResponseDto(cinema));
        }
        catch (CinemaServiceException ex)
        {
            _logger.LogWarning(ex, "Cinema not found by ID {Id}", id);
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting cinema by ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("all")]
    [ProducesResponseType(typeof(IEnumerable<CinemaResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<CinemaResponseDto>>> GetAll()
    {
        try
        {
            var cinemas = await _cinemaService.GetAllCinemasAsync();
            return Ok(cinemas.Select(_dtoConverter.ToResponseDto));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all cinemas");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(CinemaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CinemaResponseDto>> Update(Guid id, [FromBody] CinemaRequestDto requestDto)
    {
        try
        {
            var cinema = _dtoConverter.ToDomain(requestDto, id);
            var updatedCinema = await _cinemaService.UpdateCinemaAsync(cinema);
            return Ok(_dtoConverter.ToResponseDto(updatedCinema));
        }
        catch (CinemaServiceException ex)
        {
            _logger.LogWarning(ex, "Error updating cinema with ID {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating cinema with ID {Id}", id);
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
            await _cinemaService.DeleteCinemaAsync(id);
            return NoContent();
        }
        catch (CinemaServiceException ex)
        {
            _logger.LogWarning(ex, "Cinema not found for deletion with ID {Id}", id);
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting cinema with ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }
}
