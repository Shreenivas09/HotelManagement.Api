using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;


namespace HotelManagement.Api.Models;

[Index("Name", Name = "UQ__Categori__737584F6F9818EAF", IsUnique = true)]
public partial class Category
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }
    
    [InverseProperty("Category")]
    public virtual ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
}
