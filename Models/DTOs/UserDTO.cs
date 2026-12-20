using System.ComponentModel.DataAnnotations;

namespace Maktabti.Models.DTOs;

public record UserDisplayModel(string Id, string UserName, string Email, bool IsAdmin, bool IsBlocked, int OrderCount);

public class AddUserDTO
{
    [Required]
    [EmailAddress]
    public string? Email { get; set; }

    [Required]
    [DataType(DataType.Password)]
    public string? Password { get; set; }

    [Display(Name = "Administrator")]
    public bool IsAdmin { get; set; }
}

public class UpdateUserDTO
{
    [Required]
    public string Id { get; set; } = "";

    public string? Email { get; set; }

    [Required]
    [MaxLength(50)]
    [Display(Name = "User name")]
    public string? UserName { get; set; }

    [Display(Name = "Administrator")]
    public bool IsAdmin { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "New password")]
    public string? NewPassword { get; set; }
}
