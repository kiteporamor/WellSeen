using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Web.Dtos;

public class UpdateSessionSeatStatusDto
{
    [Required]
    [EnumDataType(typeof(SessionSeatStatusEnum))]
    public SessionSeatStatusEnum Status { get; set; }
}