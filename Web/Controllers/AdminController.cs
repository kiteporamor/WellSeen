using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Exceptions;
using Domain.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Web.Dtos;
using Web.Dtos;
using Web.Converters;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly ILogger<AdminController> _logger;
    private readonly AdminDtoConverter _dtoConverter;

    public AdminController(IAdminService adminService, ILogger<AdminController> logger, 
        AdminDtoConverter dtoConverter)
    {
        _adminService = adminService;
        _logger = logger;
        _dtoConverter = dtoConverter;
    }

    /// <summary>
    /// Создать нового администратора
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(AdminResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AdminResponseDto>> CreateAdmin([FromBody] AdminRequestDto createDto)
    {
        try
        {
            _logger.LogInformation("Creating new admin with login {Login}", createDto.Login);
            
            var admin = _dtoConverter.ToDomain(createDto);
            var createdAdmin = await _adminService.CreateAdminAsync(admin);
            var resultDto = _dtoConverter.ToResponseDto(createdAdmin);

            return CreatedAtAction(nameof(GetAdminById), new { id = resultDto.Id }, resultDto);
        }
        catch (AdminServiceException ex)
        {
            _logger.LogWarning(ex, "Conflict when creating admin");
            return Conflict(ex.Message);
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when creating admin");
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating admin");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Получить администратора по ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(AdminResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AdminResponseDto>> GetAdminById(Guid id)
    {
        try
        {
            _logger.LogDebug("Getting admin by ID {Id}", id);
            
            var admin = await _adminService.GetAdminByIdAsync(id);
            return Ok(_dtoConverter.ToResponseDto(admin));
        }
        catch (AdminServiceException ex)
        {
            _logger.LogWarning(ex, "Admin not found by ID {Id}", id);
            return NotFound(ex.Message);
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when getting admin by ID {Id}", id);
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting admin by ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Получить всех администраторов
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AdminResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<AdminResponseDto>>> GetAllAdmins()
    {
        try
        {
            _logger.LogDebug("Getting all admins");
            
            var admins = await _adminService.GetAllAdminsAsync();
            return Ok(admins.Select(_dtoConverter.ToResponseDto));
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when getting all admins");
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all admins");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Обновить данные администратора
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(AdminResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AdminResponseDto>> UpdateAdmin(Guid id, [FromBody] AdminRequestDto updateRequestDto)
    {
        try
        {
            _logger.LogInformation("Updating admin with ID {Id}", id);
            
            var admin = _dtoConverter.ToDomain(updateRequestDto, id);
            var updatedAdmin = await _adminService.UpdateAdminAsync(admin);
            return Ok(_dtoConverter.ToResponseDto(updatedAdmin));
        }
        catch (AdminServiceException ex)
        {
            _logger.LogWarning(ex, "Admin not found for update with ID {Id}", id);
            return NotFound(ex.Message);
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when updating admin with ID {Id}", id);
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating admin with ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Удалить администратора
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteAdmin(Guid id)
    {
        try
        {
            _logger.LogInformation("Deleting admin with ID {Id}", id);
            
            await _adminService.DeleteAdminAsync(id);
            return NoContent();
        }
        catch (AdminServiceException ex)
        {
            _logger.LogWarning(ex, "Admin not found for deletion with ID {Id}", id);
            return NotFound(ex.Message);
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when deleting admin with ID {Id}", id);
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting admin with ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }
}
