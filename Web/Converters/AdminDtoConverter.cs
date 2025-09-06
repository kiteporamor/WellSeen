using Domain.Models;
using Web.Dtos;

namespace Web.Converters;

public class AdminDtoConverter
{
    public Admin ToDomain(AdminRequestDto dto, Guid? id = null)
    {
        return new Admin
        {
            Id = id ?? Guid.NewGuid(),
            CinemaId = dto.CinemaId,
            Name = dto.Name,
            Login = dto.Login,
            Password = dto.Password
        };
    }

    public AdminResponseDto ToResponseDto(Admin admin)
    {
        return new AdminResponseDto
        {
            Id = admin.Id,
            CinemaId = admin.CinemaId,
            Name = admin.Name,
            Login = admin.Login 
        };
    }
}