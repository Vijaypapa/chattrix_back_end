using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Chattrix.Domain.Entities;

[Table("UserPhotos")]
public partial class UserPhoto
{
    [Key]
    public int PhotoId { get; set; }

    public int UserId { get; set; }

    [StringLength(500)]
    public string PhotoUrl { get; set; } = null!;

    [StringLength(20)]
    public string? PhotoType { get; set; }

    public bool? IsPrimary { get; set; }

    public bool? IsVerified { get; set; }

    public int? OrderIndex { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    // Relationships
    [ForeignKey("UserId")]
    [InverseProperty("UserPhotos")]
    public virtual User User { get; set; } = null!;
}
