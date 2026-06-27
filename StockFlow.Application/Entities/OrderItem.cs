using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace StockFlow.Application.Entities;

public class OrderItem : BaseEntity
{
    [Column("quantity")]
    public int Quantity { get; set; }

    [Precision(18, 2)]
    [Column("unitPrice")]
    public decimal UnitPrice { get; set; }

    [Required]
    [MaxLength(150)]
    [Column("productName")]
    public string ProductName { get; set; } = string.Empty;

    [Column("orderId")]
    public int OrderId { get; set; }

    [Column("productId")]
    public int ProductId { get; set; }

    #region Navigation Properties

    public Order Order { get; set; } = null!;

    public Product Product { get; set; } = null!;

    #endregion Navigation Properties
}