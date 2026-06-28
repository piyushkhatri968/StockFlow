using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Enums;

namespace StockFlow.Application.Entities;

[Index(nameof(Email), IsUnique = true)]
public class User : BaseEntity
{
    [Required]
    [MaxLength(256)]
    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(256)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Column("passwordHash")]
    public string PasswordHash { get; set; } = string.Empty;

    [Column("role")]
    public UserRole Role { get; set; } = UserRole.User;
}