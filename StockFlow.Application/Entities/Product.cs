using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace StockFlow.Application.Entities;

[Index(nameof(Sku), IsUnique = true)]
public class Product : BaseEntity
{
    [Required]
    [MaxLength(150)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    [Column("description")]
    public string? Description { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("sku")]
    public string Sku { get; set; } = string.Empty;

    [Precision(18, 2)]
    [Column("price")]
    public decimal Price { get; set; }

    [Column("stockQuantity")]
    public int StockQuantity { get; set; }

    [Column("categoryId")]
    public int CategoryId { get; set; }

    #region Navigation Properties

    public Category Category { get; set; } = null!;
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    #endregion Navigation Properties
}