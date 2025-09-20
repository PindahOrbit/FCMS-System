using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FCMS_System.Models;

public partial class Tenant
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("user_id")]
    [StringLength(450)]
    public string UserId { get; set; } = null!;

    [Column("unit_id")]
    public int UnitId { get; set; }

    [Column("lease_start")]
    public DateOnly LeaseStart { get; set; }

    [Column("lease_end")]
    public DateOnly? LeaseEnd { get; set; }

    [Column("contact_number")]
    [StringLength(50)]
    public string? ContactNumber { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [InverseProperty("Tenant")]
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    [ForeignKey("UnitId")]
    [InverseProperty("Tenants")]
    public virtual Unit Unit { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("Tenants")]
    public virtual User User { get; set; } = null!;
}
