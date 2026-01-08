using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.Api.Models;

[Index("TableId", Name = "IX_Orders_TableId")]
public partial class Order
{
    [Key]
    public int Id { get; set; }

    public int TableId { get; set; }

    [StringLength(20)]
    public string OrderStatus { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ClosedAt { get; set; }

    [InverseProperty("Order")]
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    [ForeignKey("TableId")]
    [InverseProperty("Orders")]
    public virtual Table Table { get; set; } = null!;
}
