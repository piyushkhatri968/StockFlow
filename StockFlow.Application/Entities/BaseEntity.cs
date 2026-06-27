using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StockFlow.Application.Entities;

public class BaseEntity
{

    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("createdAt")]
    public DateTimeOffset CreatedAt { get; set; }

    [Column("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; set; }
}