using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StockFlow.Application.Entities;

public class Category : BaseEntity
{
    [Required]
    [MaxLength(100)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    [Column("description")]
    public string? Description { get; set; }

    #region Navigation Properties

    public ICollection<Product> Products { get; set; } = new List<Product>();
    
    #endregion Navigation Properties
}