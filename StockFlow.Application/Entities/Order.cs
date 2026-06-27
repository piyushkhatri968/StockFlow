using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Enums;

namespace StockFlow.Application.Entities;

[Index(nameof(OrderNumber), IsUnique = true)]
public class Order : BaseEntity
{
    [Required]
    [MaxLength(50)]
    [Column("orderNumber")]
    public string OrderNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    [Column("customerName")]
    public string CustomerName { get; set; } = string.Empty;

    [Column("status")]
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [NotMapped]
    public decimal TotalAmount => OrderItems.Sum(i => i.Quantity * i.UnitPrice);

    #region Navigation Properties

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    #endregion Navigation Properties
}