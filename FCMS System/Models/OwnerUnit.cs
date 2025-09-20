using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FCMS_System.Models;

[Index("OwnerId", "UnitId", Name = "UQ_OwnerUnits", IsUnique = true)]
public partial class OwnerUnit
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("owner_id")]
    public int OwnerId { get; set; }

    [Column("unit_id")]
    public int UnitId { get; set; }

    [Column("ownership_start")]
    public DateOnly OwnershipStart { get; set; }

    [Column("ownership_end")]
    public DateOnly? OwnershipEnd { get; set; }

    [ForeignKey("OwnerId")]
    [InverseProperty("OwnerUnits")]
    public virtual Owner Owner { get; set; } = null!;

    [ForeignKey("UnitId")]
    [InverseProperty("OwnerUnits")]
    public virtual Unit Unit { get; set; } = null!;
}
