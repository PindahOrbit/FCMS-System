using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FCMS_System.Models;

public partial class Visitor
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("unit_id")]
    public int? UnitId { get; set; }

    [Column("name")]
    [StringLength(200)]
    public string Name { get; set; } = null!;

    [Column("contact_number")]
    [StringLength(50)]
    public string? ContactNumber { get; set; }

    [Column("visit_reason")]
    [StringLength(300)]
    public string? VisitReason { get; set; }

    [Column("check_in")]
    public DateTime CheckIn { get; set; }

    [Column("check_out")]
    public DateTime? CheckOut { get; set; }

    [Column("created_by")]
    [StringLength(450)]
    public string CreatedBy { get; set; } = null!;

    [ForeignKey("CreatedBy")]
    [InverseProperty("Visitors")]
    public virtual User CreatedByNavigation { get; set; } = null!;

    [ForeignKey("UnitId")]
    [InverseProperty("Visitors")]
    public virtual Unit? Unit { get; set; }
}
