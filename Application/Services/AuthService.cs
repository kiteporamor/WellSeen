using Application.Services;
using Domain.Exceptions;
using Domain.Interfaces.Repositories;
using Domain.Interfaces.Services;
using Domain.Models;
using Microsoft.Extensions.Logging;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IAdminRepository _adminRepository;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepository,
        IAdminRepository adminRepository,
        IJwtService jwtService,
        IPasswordHasher passwordHasher, 
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _adminRepository = adminRepository;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<AuthResult> RegisterUserAsync(string name, DateTime birthday, string login, string password)
    {
        try
        {
            var existingUser = await _userRepository.GetByLoginAsync(login);
            if (existingUser != null)
            {
                _logger.LogWarning("Registration failed - user with login {Login} already exists", login);
                throw new Exception("User with this login already exists");
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = name,
                Birthday = birthday,
                Login = login,
                Password = _passwordHasher.Hash(password),
                BonusPoints = 0
            };

            await _userRepository.AddAsync(user);
            _logger.LogInformation("User registered successfully with ID: {UserId}", user.Id);
            
            var token = _jwtService.GenerateToken(user.Id, user.Login, "user_role");
            return new AuthResult { Token = token, UserId = user.Id };
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during user registration for login: {Login}", login);
            throw;
        }
    }

    public async Task<AuthResult> AuthenticateUserAsync(string login, string password)
    {
        try
        {
            var user = await _userRepository.GetByLoginAsync(login);
            if (user == null)
            {
                _logger.LogWarning("Authentication failed - user with login {Login} not found", login);
                throw new Exception("User not found");
            }

            if (!_passwordHasher.Verify(user.Password, password))
            {
                _logger.LogWarning("Authentication failed - invalid password for user {Login}", login);
                throw new Exception("Invalid password");
            }

            var token = _jwtService.GenerateToken(user.Id, user.Login, "user_role");
            _logger.LogInformation("User authenticated successfully. User ID: {UserId}", user.Id);
            
            return new AuthResult { Token = token, UserId = user.Id };
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during user authentication for login: {Login}", login);
            throw;
        }
    }

    public async Task<AuthResult> AuthenticateAdminAsync(string login, string password)
    {
        try
        {
            var admin = await _adminRepository.GetByLoginAsync(login);
            if (admin == null)
            {
                _logger.LogWarning("Authentication failed - admin with login {Login} not found", login);
                throw new Exception("Admin not found");
            }

            if (!_passwordHasher.Verify(admin.Password, password))
            {
                _logger.LogWarning("Authentication failed - invalid password for admin {Login}", login);
                throw new Exception("Invalid password");
            }

            var token = _jwtService.GenerateToken(admin.Id, admin.Login, "admin_role");
            _logger.LogInformation("Admin authenticated successfully. Admin ID: {AdminId}", admin.Id);
            
            return new AuthResult { Token = token, UserId = admin.Id };
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during admin authentication for login: {Login}", login);
            throw;
        }
    }
}