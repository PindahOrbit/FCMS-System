using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FCMS_System.Models;

public partial class Owner
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("user_id")]
    [StringLength(450)]
    public string UserId { get; set; } = null!;

    [Column("contact_number")]
    [StringLength(50)]
    public string? ContactNumber { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [InverseProperty("Owner")]
    public virtual ICollection<OwnerUnit> OwnerUnits { get; set; } = new List<OwnerUnit>();

    [InverseProperty("Owner")]
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    [ForeignKey("UserId")]
    [InverseProperty("Owners")]
    public virtual User User { get; set; } = null!;
}
