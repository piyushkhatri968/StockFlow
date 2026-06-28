using System.ComponentModel.DataAnnotations;

namespace StockFlow.Application.DTOs.Auth;

public class RegisterRequest
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Email address must be in correct format.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Name is required.")]
    [MaxLength(256)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
    public string Password { get; set; } = string.Empty;
}
