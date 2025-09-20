using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FCMS_System.Models;

public partial class ComplianceRecord
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("property_id")]
    public int PropertyId { get; set; }

    [Column("authority_user_id")]
    [StringLength(450)]
    public string AuthorityUserId { get; set; } = null!;

    [Column("compliance_type")]
    [StringLength(100)]
    public string ComplianceType { get; set; } = null!;

    [Column("status")]
    [StringLength(50)]
    public string Status { get; set; } = null!;

    [Column("report_date")]
    public DateTime ReportDate { get; set; }

    [Column("remarks")]
    [StringLength(500)]
    public string? Remarks { get; set; }

    [ForeignKey("AuthorityUserId")]
    [InverseProperty("ComplianceRecords")]
    public virtual User AuthorityUser { get; set; } = null!;

    [ForeignKey("PropertyId")]
    [InverseProperty("ComplianceRecords")]
    public virtual Property Property { get; set; } = null!;
}
