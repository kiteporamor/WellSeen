using Domain.Models;
using Domain.Interfaces;
using Domain.Exceptions;
using Domain.Interfaces.Repositories;
using Domain.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class AdminService : IAdminService
{
    private readonly IAdminRepository _adminRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<AdminService> _logger;

    public AdminService(
        IAdminRepository adminRepository,
        IPasswordHasher passwordHasher,
        ILogger<AdminService> logger)
    {
        _adminRepository = adminRepository;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<Admin> CreateAdminAsync(Admin admin)
    {
        try
        {
            var existingAdmin = await _adminRepository.GetByLoginAsync(admin.Login);
            if (existingAdmin != null)
            {
                throw new AdminServiceException($"Admin with login {admin.Login} already exists");
            }

            admin.Password = _passwordHasher.Hash(admin.Password);
            
            var createdAdmin = await _adminRepository.AddAsync(admin);
            _logger.LogInformation("Admin with ID {AdminId} created successfully", createdAdmin.Id);
        
            return createdAdmin;
        }
        catch (AdminServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating admin with login {Login}", admin.Login);
            throw new AdminServiceException($"Failed to create admin with login {admin.Login}", ex);
        }
    }

    public async Task<Admin> GetAdminByIdAsync(Guid id)
    {
        try
        {
            var admin = await _adminRepository.GetByIdAsync(id);
            if (admin == null)
            {
                throw new AdminServiceException($"Admin with ID {id} not found");
            }

            _logger.LogTrace("Admin with ID {AdminId} found successfully", id);
            return admin;
        }
        catch (AdminServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting admin by ID {AdminId}", id);
            throw new AdminServiceException($"Failed to get admin with ID {id}", ex);
        }
    }

    public async Task<Admin> GetAdminByLoginAsync(string login)
    {
        try
        {
            var admin = await _adminRepository.GetByLoginAsync(login);
            if (admin == null)
            {
                throw new AdminServiceException($"Admin with login {login} not found");
            }

            _logger.LogTrace("Admin with login {AdminLogin} created successfully", login);
            return admin;
        }
        catch (AdminServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting admin by login {Login}", login);
            throw new AdminServiceException($"Failed to get admin with login {login}", ex);
        }
    }

    public async Task<IEnumerable<Admin>> GetAllAdminsAsync()
    {
        try
        {
            var admins = await _adminRepository.GetAllAsync();
            _logger.LogTrace("Retrieved {Count} admins", admins.Count());
            
            return admins;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all admins");
            throw new AdminServiceException("Failed to get all admins", ex);
        }
    }

    public async Task<Admin> UpdateAdminAsync(Admin admin)
    {
        try
        {
            var existingAdmin = await _adminRepository.GetByIdAsync(admin.Id);
            if (existingAdmin == null)
            {
                throw new AdminServiceException($"Admin with ID {admin.Id} not found");
            }
            
            if (admin.Password != existingAdmin.Password)
                admin.Password = _passwordHasher.Hash(admin.Password);

            var updatedAdmin = await _adminRepository.UpdateAsync(admin);
            _logger.LogTrace("Admin with ID {AdminId} updated successfully", admin.Id);

            return updatedAdmin;
        }
        catch (AdminServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating admin with ID {AdminId}", admin.Id);
            throw new AdminServiceException($"Failed to update admin with ID {admin.Id}", ex);
        }
    }

    public async Task DeleteAdminAsync(Guid id)
    {
        try
        {
            var existingAdmin = await _adminRepository.GetByIdAsync(id);
            if (existingAdmin == null)
            {
                throw new AdminServiceException($"Admin with ID {id} not found");
            }

            await _adminRepository.RemoveAsync(id);
            _logger.LogTrace("Admin with ID {AdminId} deleted successfully", id);
        }
        catch (AdminServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting admin with ID {AdminId}", id);
            throw new AdminServiceException($"Failed to delete admin with ID {id}", ex);
        }
    }
}

