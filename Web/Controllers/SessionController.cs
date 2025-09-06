using Domain.Exceptions;
using Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Web.Converters;
using Web.Dtos;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SessionController : ControllerBase
{
    private readonly ISessionService _sessionService;
    private readonly ILogger<SessionController> _logger;
    private readonly SessionDtoConverter _dtoConverter;
    private readonly SessionDetailedDtoConverter _detailedDtoConverter;
    private readonly SessionFilterDtoConverter _filterDtoConverter;

    public SessionController(
        ISessionService sessionService, 
        ILogger<SessionController> logger,
        SessionDtoConverter dtoConverter,
        SessionDetailedDtoConverter detailedDtoConverter,
        SessionFilterDtoConverter filterDtoConverter)
    {
        _sessionService = sessionService;
        _logger = logger;
        _dtoConverter = dtoConverter;
        _detailedDtoConverter = detailedDtoConverter;
        _filterDtoConverter = filterDtoConverter;
    }

    [HttpPost]
    [ProducesResponseType(typeof(SessionResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SessionResponseDto>> Create([FromBody] SessionRequestDto requestDto)
    {
        try
        {
            var session = _dtoConverter.ToDomain(requestDto);
            var createdSession = await _sessionService.AddSessionAsync(session);
            return CreatedAtAction(
                nameof(GetById),
                new { id = createdSession.Id },
                _dtoConverter.ToResponseDto(createdSession));
        }
        catch (SessionServiceException ex)
        {
            _logger.LogWarning(ex, "Error creating session");
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating session");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(SessionResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SessionResponseDto>> GetById(Guid id)
    {
        try
        {
            var session = await _sessionService.GetSessionByIdAsync(id);
            return Ok(_dtoConverter.ToResponseDto(session));
        }
        catch (SessionServiceException ex)
        {
            _logger.LogWarning(ex, "Session not found by ID {Id}", id);
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting session by ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("movie/{movieId}")]
    [ProducesResponseType(typeof(IEnumerable<SessionResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<SessionResponseDto>>> GetByMovieId(Guid movieId)
    {
        try
        {
            var sessions = await _sessionService.GetSessionsByMovieIdAsync(movieId);
            return Ok(sessions.Select(_dtoConverter.ToResponseDto));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting sessions for movie {MovieId}", movieId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("hall/{hallId}")]
    [ProducesResponseType(typeof(IEnumerable<SessionResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<SessionResponseDto>>> GetByHallId(Guid hallId)
    {
        try
        {
            var sessions = await _sessionService.GetSessionsByHallIdAsync(hallId);
            return Ok(sessions.Select(_dtoConverter.ToResponseDto));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting sessions for hall {HallId}", hallId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("all")]
    [ProducesResponseType(typeof(IEnumerable<SessionResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<SessionResponseDto>>> GetAll()
    {
        try
        {
            var sessions = await _sessionService.GetAllSessionsAsync();
            return Ok(sessions.Select(_dtoConverter.ToResponseDto));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all sessions");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(SessionResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SessionResponseDto>> Update(Guid id, [FromBody] SessionRequestDto requestDto)
    {
        try
        {
            var session = _dtoConverter.ToDomain(requestDto, id);
            var updatedSession = await _sessionService.UpdateSessionAsync(session);
            return Ok(_dtoConverter.ToResponseDto(updatedSession));
        }
        catch (SessionServiceException ex)
        {
            _logger.LogWarning(ex, "Error updating session with ID {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating session with ID {Id}", id);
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
            await _sessionService.DeleteSessionAsync(id);
            return NoContent();
        }
        catch (SessionServiceException ex)
        {
            _logger.LogWarning(ex, "Session not found for deletion with ID {Id}", id);
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting session with ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("filtered")]
    [ProducesResponseType(typeof(IEnumerable<SessionDetailedResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetFilteredSessions([FromQuery] SessionFilterDto filterDto)
    {
        try
        {
            var sessions = await _sessionService.GetFilteredSessionsDetailedAsync(
                _filterDtoConverter.ToDomain(filterDto));
            return Ok(sessions.Select(_detailedDtoConverter.ToResponseDto));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting filtered detailed sessions");
            return StatusCode(500, "Internal server error");
        }
    }
}
