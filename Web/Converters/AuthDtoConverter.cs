using Domain.Models;
using Web.Dtos.Auth;

namespace Web.Converters;

public class AuthDtoConverter
{
    public AuthResult ToDomain(AuthResponseDto dto)
    {
        return new AuthResult
        {
            Token = dto.Token,
            UserId = dto.UserId
        };
    }

    public AuthResponseDto ToResponseDto(AuthResult authResult)
    {
        return new AuthResponseDto
        {
            Token = authResult.Token,
            UserId = authResult.UserId
        };
    }
}