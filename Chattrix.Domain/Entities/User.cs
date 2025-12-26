using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Chattrix.Domain.Entities;

[Table("Users")]
public partial class User
{
    [Key]
    public int UserId { get; set; }

    public string GuidId { get; set; }

    public int RoleId { get; set; }

    [StringLength(50)]
    public string Username { get; set; } = null!;

    [StringLength(100)]
    public string Email { get; set; } = null!;

    [StringLength(255)]
    public string PasswordHash { get; set; } = null!;

    [StringLength(50)]
    public string FirstName { get; set; } = null!;

    [StringLength(50)]
    public string LastName { get; set; } = null!;

    [Column(TypeName = "date")]
    public DateTime DateOfBirth { get; set; }

    [StringLength(20)]
    public string Gender { get; set; } = null!;

    [StringLength(20)]
    public string InterestedIn { get; set; } = null!;

    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    public bool? IsEmailVerified { get; set; }

    public bool? IsPhoneVerified { get; set; }

    public bool? IsProfileComplete { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsPremium { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DeletedAt { get; set; }

    public int? LocationId { get; set; }

    // Relationships
    [ForeignKey("LocationId")]
    [InverseProperty("Users")]
    public virtual Location? Location { get; set; }

    [InverseProperty("User")]
    public virtual UserProfile? UserProfile { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<UserPhoto> UserPhotos { get; set; } = new List<UserPhoto>();

    [InverseProperty("Sender")]
    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();

    [InverseProperty("Receiver")]
    public virtual ICollection<Message> ReceivedMessages { get; set; } = new List<Message>();

    [InverseProperty("Role")]
    public virtual ICollection<Role> Role { get; set; } = new List<Role>();
}
