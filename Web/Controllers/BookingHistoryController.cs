using Domain.Exceptions;
using Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Web.Converters;
using Web.Dtos;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class BookingHistoryController : ControllerBase
{
    private readonly IBookingHistoryService _service;
    private readonly ILogger<BookingHistoryController> _logger;
    private readonly BookingHistoryDtoConverter _converter;

    public BookingHistoryController(
        IBookingHistoryService service, 
        ILogger<BookingHistoryController> logger,
        BookingHistoryDtoConverter converter)
    {
        _service = service;
        _logger = logger;
        _converter = converter;
    }

    /// <summary>
    /// Добавить запись в историю бронирований
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(BookingHistoryResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BookingHistoryResponseDto>> Add([FromBody] BookingHistoryRequestDto requestDto)
    {
        try
        {
            _logger.LogInformation("Adding new booking history record");
            
            var history = _converter.ToDomain(requestDto);
            var result = await _service.AddHistoryRecordAsync(history);
            
            _logger.LogInformation("Booking history record added with ID {RecordId}", result.Id);
            
            return CreatedAtAction(
                nameof(GetById), 
                new { id = result.Id }, 
                _converter.ToResponseDto(result));
        }
        catch (BookingHistoryServiceException ex) when (ex.Message.Contains("already exists"))
        {
            _logger.LogWarning(ex, "Conflict when adding booking history record");
            return Conflict(ex.Message);
        }
        catch (BookingHistoryServiceException ex)
        {
            _logger.LogWarning(ex, "Validation error when adding booking history");
            return BadRequest(ex.Message);
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when adding booking history record");
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding booking history record");
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }

    /// <summary>
    /// Получить запись истории бронирования по ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(BookingHistoryResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BookingHistoryResponseDto>> GetById(Guid id)
    {
        try
        {
            _logger.LogDebug("Getting booking history record by ID {RecordId}", id);
            
            var record = await _service.GetHistoryRecordByIdAsync(id);
            
            if (record == null)
            {
                _logger.LogWarning("Booking history record not found: {RecordId}", id);
                return NotFound();
            }
            
            return Ok(_converter.ToResponseDto(record));
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when getting booking history record {RecordId}", id);
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting booking history by ID: {Id}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }

    /// <summary>
    /// Получить историю бронирований по ID бронирования
    /// </summary>
    [HttpGet("booking/{bookingId}")]
    [ProducesResponseType(typeof(IEnumerable<BookingHistoryResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<BookingHistoryResponseDto>>> GetByBooking(Guid bookingId)
    {
        try
        {
            _logger.LogDebug("Getting booking history for booking {BookingId}", bookingId);
            
            var records = await _service.GetHistoryByBookingAsync(bookingId);
            return Ok(records.Select(_converter.ToResponseDto));
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when getting history for booking {BookingId}", bookingId);
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting booking history for booking: {BookingId}", bookingId);
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }
    
    /// <summary>
    /// Получить историю бронирований по ID сеанса
    /// </summary>
    [HttpGet("session/{sessionId}")]
    [ProducesResponseType(typeof(IEnumerable<BookingHistoryResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<BookingHistoryResponseDto>>> GetBySession(Guid sessionId)
    {
        try
        {
            _logger.LogDebug("Getting booking history for session {SessionId}", sessionId);
            
            var records = await _service.GetHistoryBySessionAsync(sessionId);
            return Ok(records.Select(_converter.ToResponseDto));
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when getting history for session {SessionId}", sessionId);
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting booking history for session: {SessionId}", sessionId);
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }

    /// <summary>
    /// Получить всю историю бронирований
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<BookingHistoryResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<BookingHistoryResponseDto>>> GetAll()
    {
        try
        {
            _logger.LogDebug("Getting all booking history records");
            
            var records = await _service.GetAllHistoryRecordsAsync();
            return Ok(records.Select(_converter.ToResponseDto));
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when getting all booking history records");
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all booking history records");
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }

    /// <summary>
    /// Удалить запись истории бронирования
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
            _logger.LogInformation("Deleting booking history record {RecordId}", id);
            
            await _service.DeleteHistoryRecordAsync(id);
            
            _logger.LogInformation("Booking history record deleted: {RecordId}", id);
            
            return NoContent();
        }
        catch (BookingHistoryServiceException ex)
        {
            _logger.LogWarning(ex, "Booking history not found for deletion: {Id}", id);
            return NotFound(ex.Message);
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when deleting booking history record {RecordId}", id);
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting booking history: {Id}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }
}