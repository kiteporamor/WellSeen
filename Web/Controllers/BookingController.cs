using Domain.Exceptions;
using Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Web.Converters;
using Web.Dtos;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class BookingController : ControllerBase
{
    private readonly IBookingService _bookingService;
    private readonly ILogger<BookingController> _logger;
    private readonly BookingDtoConverter _dtoConverter;
    private readonly BookParamsDtoConverter _paramsDtoConverter;
    private readonly BookingViewDtoConverter _viewDtoConverter;
 
    public BookingController(
        IBookingService bookingService,
        ILogger<BookingController> logger,
        BookingDtoConverter dtoConverter,
        BookParamsDtoConverter paramsDtoConverter,
        BookingViewDtoConverter viewDtoConverter)
    {
        _bookingService = bookingService;
        _logger = logger;
        _dtoConverter = dtoConverter;
        _paramsDtoConverter = paramsDtoConverter;
        _viewDtoConverter = viewDtoConverter;
    }

    /// <summary>
    /// Создать новое бронирование
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(BookingResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BookingResponseDto>> Create([FromBody] BookingRequestDto requestDto)
    {
        try
        {
            _logger.LogInformation("Creating new booking");
            
            var booking = _paramsDtoConverter.ToDomain(requestDto);
            var createdBooking = await _bookingService.AddBookingAsync(booking);
            
            _logger.LogInformation("Booking created with ID {BookingId}", createdBooking.Id);
            
            return CreatedAtAction(
                nameof(GetById),
                new { id = createdBooking.Id },
                _dtoConverter.ToResponseDto(createdBooking));
        }
        catch (BookingServiceException ex) when (ex.Message.Contains("already exists"))
        {
            _logger.LogWarning(ex, "Conflict when creating booking");
            return Conflict(ex.Message);
        }
        catch (BookingServiceException ex)
        {
            _logger.LogWarning(ex, "Bad request when creating booking");
            return BadRequest(ex.Message);
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when creating booking");
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating booking");
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }

    /// <summary>
    /// Получить бронирование по ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(BookingResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BookingResponseDto>> GetById(Guid id)
    {
        try
        {
            _logger.LogDebug("Getting booking by ID {BookingId}", id);
            
            var booking = await _bookingService.GetBookingByIdAsync(id);
            return Ok(_dtoConverter.ToResponseDto(booking));
        }
        catch (BookingServiceException ex)
        {
            _logger.LogWarning(ex, "Booking not found by ID {BookingId}", id);
            return NotFound(ex.Message);
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when getting booking by ID {BookingId}", id);
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting booking by ID {BookingId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }
    
    /// <summary>
    /// Получить детализированное бронирование по ID
    /// </summary>
    [HttpGet("detailed_{id}")]
    [ProducesResponseType(typeof(BookingViewResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BookingViewResponseDto>> GetDetailedById(Guid id)
    {
        try
        {
            _logger.LogDebug("Getting detailed booking by ID {BookingId}", id);
            
            var booking = await _bookingService.GetDetailedBookingByIdAsync(id);
            return Ok(_viewDtoConverter.ToResponseDto(booking));
        }
        catch (BookingServiceException ex)
        {
            _logger.LogWarning(ex, "Booking not found by ID {BookingId}", id);
            return NotFound(ex.Message);
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when getting booking by ID {BookingId}", id);
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting booking by ID {BookingId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }

    /// <summary>
    /// Получить бронирования пользователя
    /// </summary>
    [HttpGet("user/{userId}")]
    [ProducesResponseType(typeof(IEnumerable<BookingResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<BookingResponseDto>>> GetByUserId(Guid userId)
    {
        try
        {
            _logger.LogDebug("Getting bookings for user {UserId}", userId);
            
            var bookings = await _bookingService.GetBookingByUserIdAsync(userId);
            return Ok(bookings.Select(_dtoConverter.ToResponseDto));
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when getting bookings for user {UserId}", userId);
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting bookings for user {UserId}", userId);
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }
    
    /// <summary>
    /// Получить детализированные бронирования пользователя
    /// </summary>
    [HttpGet("detailed_user/{userId}")]
    [ProducesResponseType(typeof(IEnumerable<BookingViewResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<BookingViewResponseDto>>> GetDetailedByUserId(Guid userId)
    {
        try
        {
            _logger.LogDebug("Getting bookings for user {UserId}", userId);
            
            var bookings = await _bookingService.GetDetailedBookingByUserIdAsync(userId);
            return Ok(bookings.Select(_viewDtoConverter.ToResponseDto));
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when getting bookings for user {UserId}", userId);
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting bookings for user {UserId}", userId);
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }

    /// <summary>
    /// Получить все бронирования
    /// </summary>
    [HttpGet("all")]
    [ProducesResponseType(typeof(IEnumerable<BookingResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<BookingResponseDto>>> GetAll()
    {
        try
        {
            _logger.LogDebug("Getting all bookings");
            
            var bookings = await _bookingService.GetAllBookingsAsync();
            return Ok(bookings.Select(_dtoConverter.ToResponseDto));
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when getting all bookings");
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all bookings");
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }
    
    /// <summary>
    /// Обновить статус бронирования
    /// </summary>
    [HttpPatch("{id}/status")]
    [ProducesResponseType(typeof(BookingResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BookingResponseDto>> UpdateStatus(
        Guid id,
        [FromBody] UpdateBookingStatusDto statusDto)
    {
        try
        {
            _logger.LogInformation("Updating status for booking with ID {BookingId}", id);
            
            var updatedBooking = await _bookingService.UpdateBookingStatusAsync(id, statusDto.NewStatus);
            
            _logger.LogInformation("Status updated for booking with ID {BookingId}", id);
            
            return Ok(_dtoConverter.ToResponseDto(updatedBooking));
        }
        catch (BookingServiceException ex)
        {
            _logger.LogWarning(ex, "Error updating booking status with ID {BookingId}", id);
            return BadRequest(ex.Message);
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when updating booking status with ID {BookingId}", id);
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating booking status with ID {BookingId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }

    /// <summary>
    /// Удалить бронирование
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            _logger.LogInformation("Deleting booking with ID {BookingId}", id);
            
            await _bookingService.DeleteBookingAsync(id);
            
            _logger.LogInformation("Booking with ID {BookingId} deleted successfully", id);
            
            return NoContent();
        }
        catch (BookingServiceException ex)
        {
            _logger.LogWarning(ex, "Booking not found for deletion with ID {BookingId}", id);
            return NotFound(ex.Message);
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when deleting booking with ID {BookingId}", id);
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting booking with ID {BookingId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }
}