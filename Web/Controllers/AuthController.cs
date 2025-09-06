using System.Security.Claims;
using Domain.Interfaces.Repositories;
using Domain.Interfaces.Services;
using Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Web.Dtos.Auth;
using Microsoft.Extensions.Logging;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IAuthService authService, 
        IUserRepository userRepository,
        ILogger<AuthController> logger)
    {
        _authService = authService;
        _userRepository = userRepository;
        _logger = logger;
    }
    
    /// <summary>
    /// Получить claims текущего пользователя
    /// </summary>
    [HttpGet("claims")]
    [Authorize]
    [ProducesResponseType(typeof(IEnumerable<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public IActionResult GetClaims()
    {
        try
        {
            _logger.LogTrace("Getting claims for authenticated user");
            return Ok(User.Claims.Select(c => new { c.Type, c.Value }));
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when getting claims");
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting claims");
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }

    /// <summary>
    /// Зарегистрировать нового пользователя
    /// </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
    {
        try
        {
            _logger.LogInformation("Registering new user with login {Login}", request.Login);
            
            var result = await _authService.RegisterUserAsync(
                request.Name,
                request.Birthday,
                request.Login,
                request.Password);

            return Ok(new { Token = result.Token });
        }
        catch (AuthServiceException ex) when (ex.Message.Contains("already exists"))
        {
            _logger.LogWarning(ex, "Conflict when registering user");
            return Conflict(ex.Message);
        }
        catch (AuthServiceException ex)
        {
            _logger.LogWarning(ex, "Bad request when registering user");
            return BadRequest(ex.Message);
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when registering user");
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registering user");
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }

    /// <summary>
    /// Вход для пользователя
    /// </summary>
    [HttpPost("login/user")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> LoginUser([FromBody] LoginRequestDto request)
    {
        try
        {
            _logger.LogInformation("User login attempt for {Login}", request.Login);
            
            var result = await _authService.AuthenticateUserAsync(request.Login, request.Password);
            return Ok(new { Token = result.Token });
        }
        catch (AuthServiceException ex)
        {
            _logger.LogWarning(ex, "Unauthorized user login attempt for {Login}", request.Login);
            return Unauthorized(ex.Message);
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied for user login {Login}", request.Login);
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during user login for {Login}", request.Login);
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }

    /// <summary>
    /// Вход для администратора
    /// </summary>
    [HttpPost("login/admin")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> LoginAdmin([FromBody] LoginRequestDto request)
    {
        try
        {
            _logger.LogInformation("Admin login attempt for {Login}", request.Login);
            
            var result = await _authService.AuthenticateAdminAsync(request.Login, request.Password);
            return Ok(new { Token = result.Token });
        }
        catch (AuthServiceException ex)
        {
            _logger.LogWarning(ex, "Unauthorized admin login attempt for {Login}", request.Login);
            return Unauthorized(ex.Message);
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied for admin login {Login}", request.Login);
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during admin login for {Login}", request.Login);
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }

    /// <summary>
    /// Получить профиль текущего пользователя
    /// </summary>
    [HttpGet("profile")]
    [Authorize]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetProfile()
    {
        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _logger.LogInformation("Getting profile for user {UserId}", userId);
            
            var user = await _userRepository.GetByIdAsync(userId);
            
            if (user == null)
            {
                _logger.LogWarning("User {UserId} not found", userId);
                return NotFound("User not found");
            }

            return Ok(new
            {
                user.Id,
                user.Name,
                user.Login,
                user.Birthday,
                user.BonusPoints
            });
        }
        catch (PermissionDeniedRepositoryException ex)
        {
            _logger.LogWarning(ex, "Permission denied when getting profile");
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting profile");
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }
}
