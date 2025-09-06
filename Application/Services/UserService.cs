using Domain.Models;
using Domain.Interfaces.Services;
using Domain.Interfaces.Repositories;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Domain.Enums;

namespace Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<UserService> _logger;

    public UserService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<User> AddUserAsync(User user)
    {
        try
        {
            ValidateUser(user);

            var existingUser = await _userRepository.GetByLoginAsync(user.Login);
            if (existingUser != null)
            {
                throw new UserServiceException("User with this login already exists");
            }
            
            user.Password = _passwordHasher.Hash(user.Password);

            var createdUser = await _userRepository.AddAsync(user);
            _logger.LogInformation("User with ID {UserId} created successfully", createdUser.Id);
            return createdUser;
        }
        catch (UserServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            throw new UserServiceException("Failed to create user", ex);
        }
    }

    public async Task<User?> GetUserByIdAsync(Guid id)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                throw new UserServiceException($"User with ID {id} not found");
            }
            return user;
        }
        catch (UserServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user by ID {UserId}", id);
            throw new UserServiceException($"Failed to get user with ID {id}", ex);
        }
    }

    public async Task<User?> GetUserByLoginAsync(string login)
    {
        try
        {
            var user = await _userRepository.GetByLoginAsync(login);
            if (user == null)
            {
                throw new UserServiceException($"User with login {login} not found");
            }
            return user;
        }
        catch (UserServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user by login {Login}", login);
            throw new UserServiceException($"Failed to get user by login {login}", ex);
        }
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        try
        {
            var users = await _userRepository.GetAllAsync();
            _logger.LogTrace("Retrieved {Count} users", users.Count());
            return users;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all users");
            throw new UserServiceException("Failed to get all users", ex);
        }
    }

    public async Task<User> UpdateUserAsync(User user)
    {
        try
        {
            var existingUser = await _userRepository.GetByIdAsync(user.Id);
            if (existingUser == null)
            {
                throw new UserServiceException($"User with ID {user.Id} not found");
            }

            ValidateUser(user);
            
            if (user.Password != existingUser.Password)
                user.Password = _passwordHasher.Hash(user.Password);

            var updatedUser = await _userRepository.UpdateAsync(user);
            _logger.LogInformation("User with ID {UserId} updated successfully", user.Id);
            return updatedUser;
        }
        catch (UserServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user with ID {UserId}", user.Id);
            throw new UserServiceException($"Failed to update user with ID {user.Id}", ex);
        }
    }
    
    public async Task<User> UpdateUserBonusesAsync(Guid id, double bonus)
    {
        try
        {
            var existingUser = await _userRepository.GetByIdAsync(id);
            if (existingUser == null)
            {
                throw new UserServiceException($"User with ID {id} not found");
            }

            ValidateUser(existingUser);
            existingUser.BonusPoints = bonus;
            
            var updatedUser = await _userRepository.UpdateAsync(existingUser);
            _logger.LogInformation("User with ID {UserId} updated successfully", id);
            return updatedUser;
        }
        catch (UserServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user with ID {UserId}", id);
            throw new UserServiceException($"Failed to update user with ID {id}", ex);
        }
    }

    public async Task DeleteUserAsync(Guid id)
    {
        try
        {
            var existingUser = await _userRepository.GetByIdAsync(id);
            if (existingUser == null)
            {
                throw new UserServiceException($"User with ID {id} not found");
            }

            await _userRepository.RemoveAsync(id);
            _logger.LogInformation("User with ID {UserId} deleted successfully", id);
        }
        catch (UserServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user with ID {UserId}", id);
            throw new UserServiceException($"Failed to delete user with ID {id}", ex);
        }
    }

    private void ValidateUser(User user)
    {
        if (string.IsNullOrWhiteSpace(user.Name) || user.Name.Length > 256)
            throw new UserServiceException("Name must be between 1 and 256 characters");

        if (user.Birthday > DateTime.UtcNow.Date)
            throw new UserServiceException("Birthday cannot be in the future");

        if (string.IsNullOrWhiteSpace(user.Login) || user.Login.Length < 5 || user.Login.Length > 50)
            throw new UserServiceException("Login must be between 5 and 50 characters");

        if (string.IsNullOrWhiteSpace(user.Password) || user.Password.Length < 8 || user.Password.Length > 256)
            throw new UserServiceException("Password must be between 8 and 256 characters");
    }
}
