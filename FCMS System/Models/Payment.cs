using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FCMS_System.Models;

public partial class Payment
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("tenant_id")]
    public int? TenantId { get; set; }

    [Column("owner_id")]
    public int? OwnerId { get; set; }

    [Column("unit_id")]
    public int UnitId { get; set; }

    [Column("amount", TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    [Column("payment_date")]
    public DateTime PaymentDate { get; set; }

    [Column("method")]
    [StringLength(50)]
    public string? Method { get; set; }

    [Column("reference")]
    [StringLength(100)]
    public string? Reference { get; set; }

    [ForeignKey("OwnerId")]
    [InverseProperty("Payments")]
    public virtual Owner? Owner { get; set; }

    [ForeignKey("TenantId")]
    [InverseProperty("Payments")]
    public virtual Tenant? Tenant { get; set; }

    [ForeignKey("UnitId")]
    [InverseProperty("Payments")]
    public virtual Unit Unit { get; set; } = null!;
}
