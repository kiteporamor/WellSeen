using Application.Services;
using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Web.Dtos;

namespace Web.Converters;

public class UserDtoConverter
{
    private readonly IPasswordHasher _passwordHasher;
    
    public User ToDomain(UserRequestDto dto, Guid? id = null)
    {
        return new User(
            id ?? Guid.NewGuid(),
            dto.Name,
            dto.Birthday,
            dto.Login,
            dto.Password);
    }

    public UserResponseDto ToResponseDto(User user)
    {
        return new UserResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Birthday = user.Birthday,
            Login = user.Login,
            BonusPoints = user.BonusPoints.Value
        };
    }
    
    public User ApplyUpdate(User? existingUser, UserUpdateRequestDto updateDto)
    {
        if (existingUser == null)
            return null;

        var user = new User
        (
            existingUser.Id,
            string.IsNullOrEmpty(updateDto.Name) ? existingUser.Name : updateDto.Name,
            updateDto.Birthday ?? existingUser.Birthday,
            string.IsNullOrEmpty(updateDto.Login) ? existingUser.Login : updateDto.Login,
            string.IsNullOrEmpty(updateDto.Password) ? existingUser.Password : updateDto.Password
        );
        
        return user;
    }
}
