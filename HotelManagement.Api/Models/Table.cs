using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.Api.Models;

[Index("TableNumber", Name = "UQ__Tables__E8E0DB52F4218947", IsUnique = true)]
public partial class Table
{
    [Key]
    public int Id { get; set; }

    [StringLength(20)]
    public string TableNumber { get; set; } = null!;

    public bool IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [InverseProperty("Table")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
