using Domain.Exceptions;
using Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Web.Converters;
using Web.Dtos;

namespace Web.Controllers;


[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UserController> _logger;
    private readonly UserDtoConverter _dtoConverter;

    public UserController(
        IUserService userService,
        ILogger<UserController> logger,
        UserDtoConverter dtoConverter)
    {
        _userService = userService;
        _logger = logger;
        _dtoConverter = dtoConverter;
    }

    [HttpPost]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserResponseDto>> Create([FromBody] UserRequestDto requestDto)
    {
        try
        {
            var user = _dtoConverter.ToDomain(requestDto);
            var createdUser = await _userService.AddUserAsync(user);
            return CreatedAtAction(
                nameof(GetById),
                new { id = createdUser.Id },
                _dtoConverter.ToResponseDto(createdUser));
        }
        catch (UserServiceException ex)
        {
            _logger.LogWarning(ex, "Error creating user");
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserResponseDto>> GetById(Guid id)
    {
        try
        {
            var user = await _userService.GetUserByIdAsync(id);
            return Ok(_dtoConverter.ToResponseDto(user));
        }
        catch (UserServiceException ex)
        {
            _logger.LogWarning(ex, "User not found by ID {Id}", id);
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user by ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("login/{login}")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserResponseDto>> GetByLogin(string login)
    {
        try
        {
            var user = await _userService.GetUserByLoginAsync(login);
            return Ok(_dtoConverter.ToResponseDto(user));
        }
        catch (UserServiceException ex)
        {
            _logger.LogWarning(ex, "User not found by login {Login}", login);
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user by login {Login}", login);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("all")]
    [ProducesResponseType(typeof(IEnumerable<UserResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetAll()
    {
        try
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users.Select(_dtoConverter.ToResponseDto));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all users");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserResponseDto>> Update(Guid id, [FromBody] UserUpdateRequestDto requestDto)
    {
        try
        {
            _logger.LogInformation("Trying to update user with ID {Id}", id);
            var user = await _userService.GetUserByIdAsync(id);
            var newUser = _dtoConverter.ApplyUpdate(user, requestDto);
            var updatedUser = await _userService.UpdateUserAsync(newUser);
            return Ok(_dtoConverter.ToResponseDto(updatedUser));
        }
        catch (UserServiceException ex)
        {
            _logger.LogWarning(ex, "Error updating user with ID {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user with ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }
    
    [HttpPatch("{id}")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserResponseDto>> UpdateBonus(Guid id, 
        [FromBody] UserUpdateBonusRequestDto requestDto)
    {
        try
        {
            _logger.LogInformation("Trying to update user bonuses with ID {Id}", id);
            var updatedUser = await _userService.UpdateUserBonusesAsync(id, requestDto.BonusPoints);
            return Ok(_dtoConverter.ToResponseDto(updatedUser));
        }
        catch (UserServiceException ex)
        {
            _logger.LogWarning(ex, "Error updating user with ID {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user with ID {Id}", id);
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
            await _userService.DeleteUserAsync(id);
            return NoContent();
        }
        catch (UserServiceException ex)
        {
            _logger.LogWarning(ex, "User not found for deletion with ID {Id}", id);
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user with ID {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }
}
