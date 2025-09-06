using System.ComponentModel.DataAnnotations;

namespace Web.Dtos;

public class UserUpdateBonusRequestDto
{
    [Range(0, Int32.MaxValue)]
    public double BonusPoints { get; set; }
}
