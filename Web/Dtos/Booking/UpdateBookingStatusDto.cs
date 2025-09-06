using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Web.Dtos;

public class UpdateBookingStatusDto
{
    [Required]
    [EnumDataType(typeof(BookingStatusEnum))]
    public BookingStatusEnum NewStatus { get; set; }
}