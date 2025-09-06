using Domain.Exceptions;
using Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Web.Converters;
using Web.Dtos;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class MovieController : ControllerBase
{
    private readonly IMovieService _movieService;
    private readonly ILogger<MovieController> _logger;
    private readonly MovieDtoConverter _dtoConverter;

    public MovieController(
        IMovieService movieService,
        ILogger<MovieController> logger,
        MovieDtoConverter dtoConverter)
    {
        _movieService = movieService;
        _logger = logger;
        _dtoConverter = dtoConverter;
    }

    [HttpPost]
    [ProducesResponseType(typeof(MovieResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<MovieResponseDto>> Create([FromBody] MovieRequestDto requestDto)
    {
        try
        {
            var movie = _dtoConverter.ToDomain(requestDto);
            var createdMovie = await _movieService.AddMovieAsync(movie);
            return CreatedAtAction(
                nameof(GetById),
                new { id = createdMovie.Id },
                _dtoConverter.ToResponseDto(createdMovie));
        }
        catch (MovieServiceException ex)
        {
            _logger.LogWarning(ex, "Error creating movie");
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating movie");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(MovieResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<MovieResponseDto>> GetById(Guid id)
    {
        try
        {
            var movie = await _movieService.GetMovieByIdAsync(id);
            return Ok(_dtoConverter.ToResponseDto(movie));
        }
        catch (MovieServiceException ex)
        {
            _logger.LogWarning(ex, "Movie not found by ID {Id}", id);
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting movie by ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("genre/{genre}")]
    [ProducesResponseType(typeof(IEnumerable<MovieResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<MovieResponseDto>>> GetByGenre(string genre)
    {
        try
        {
            var movies = await _movieService.GetMoviesByGenreAsync(genre);
            return Ok(movies.Select(_dtoConverter.ToResponseDto));
        }
        catch (MovieServiceException ex)
        {
            _logger.LogWarning(ex, "Error getting movies by genre {Genre}", genre);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting movies by genre {Genre}", genre);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("all")]
    [ProducesResponseType(typeof(IEnumerable<MovieResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<MovieResponseDto>>> GetAll()
    {
        try
        {
            var movies = await _movieService.GetAllMoviesAsync();
            return Ok(movies.Select(_dtoConverter.ToResponseDto));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all movies");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(MovieResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<MovieResponseDto>> Update(Guid id, [FromBody] MovieRequestDto requestDto)
    {
        try
        {
            var movie = _dtoConverter.ToDomain(requestDto, id);
            var updatedMovie = await _movieService.UpdateMovieAsync(movie);
            return Ok(_dtoConverter.ToResponseDto(updatedMovie));
        }
        catch (MovieServiceException ex)
        {
            _logger.LogWarning(ex, "Error updating movie with ID {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating movie with ID {Id}", id);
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
            await _movieService.DeleteMovieAsync(id);
            return NoContent();
        }
        catch (MovieServiceException ex)
        {
            _logger.LogWarning(ex, "Movie not found for deletion with ID {Id}", id);
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting movie with ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }
}
