using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Web.Dtos;

public class BookingHistoryRequestDto
{
    [Required]
    public Guid BookingId { get; set; }
    
    [Required]
    public Guid UserId { get; set; }
    
    [Required]
    public Guid SessionId { get; set; }
    
    [Required]
    [EnumDataType(typeof(BookingStatusEnum))]
    public BookingStatusEnum OldStatus { get; set; }
    
    [Required]
    [EnumDataType(typeof(BookingStatusEnum))]
    public BookingStatusEnum NewStatus { get; set; }
}