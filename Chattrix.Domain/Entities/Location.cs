using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Chattrix.Domain.Entities;

[Table("Locations")]
public partial class Location
{
    [Key]
    public int LocationId { get; set; }

    [StringLength(100)]
    public string City { get; set; } = null!;

    [StringLength(100)]
    public string? State { get; set; }

    [StringLength(100)]
    public string Country { get; set; } = null!;

    [Column(TypeName = "decimal(10,8)")]
    public decimal? Latitude { get; set; }

    [Column(TypeName = "decimal(11,8)")]
    public decimal? Longitude { get; set; }

    [StringLength(50)]
    public string? TimeZone { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    // Relationships
    [InverseProperty("Location")]
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
