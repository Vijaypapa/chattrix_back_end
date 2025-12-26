using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Chattrix.Domain.Entities;

[Table("Messages")]
public partial class Message
{
    [Key]
    public int MessageId { get; set; }

    public int SenderId { get; set; }

    public int ReceiverId { get; set; }

    [StringLength(20)]
    public string? MessageType { get; set; }

    [Column(TypeName = "text")]
    public string? Content { get; set; }

    [StringLength(500)]
    public string? MediaUrl { get; set; }

    public bool? IsRead { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ReadAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? SentAt { get; set; }

    // Relationships
    [ForeignKey("SenderId")]
    [InverseProperty("Messages")]
    public virtual User Sender { get; set; } = null!;

    [ForeignKey("ReceiverId")]
    [InverseProperty("ReceivedMessages")]
    public virtual User Receiver { get; set; } = null!;
}
