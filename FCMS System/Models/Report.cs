using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FCMS_System.Models;

public partial class Report
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("generated_by")]
    [StringLength(450)]
    public string GeneratedBy { get; set; } = null!;

    [Column("role")]
    [StringLength(50)]
    public string Role { get; set; } = null!;

    [Column("report_type")]
    [StringLength(100)]
    public string ReportType { get; set; } = null!;

    [Column("content")]
    public string Content { get; set; } = null!;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("GeneratedBy")]
    [InverseProperty("Reports")]
    public virtual User GeneratedByNavigation { get; set; } = null!;
}
