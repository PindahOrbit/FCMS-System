using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FCMS_System.Models;

public partial class Unit
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("property_id")]
    public int PropertyId { get; set; }

    [Column("unit_number")]
    [StringLength(50)]
    public string UnitNumber { get; set; } = null!;

    [Column("floor")]
    [StringLength(50)]
    public string? Floor { get; set; }

    [Column("size_sq_m", TypeName = "decimal(10, 2)")]
    public decimal? SizeSqM { get; set; }

    [Column("is_occupied")]
    public bool IsOccupied { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [InverseProperty("Unit")]
    public virtual ICollection<OwnerUnit> OwnerUnits { get; set; } = new List<OwnerUnit>();

    [InverseProperty("Unit")]
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    [ForeignKey("PropertyId")]
    [InverseProperty("Units")]
    public virtual Property Property { get; set; } = null!;

    [InverseProperty("Unit")]
    public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();

    [InverseProperty("Unit")]
    public virtual ICollection<Tenant> Tenants { get; set; } = new List<Tenant>();

    [InverseProperty("Unit")]
    public virtual ICollection<Visitor> Visitors { get; set; } = new List<Visitor>();
}
