using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FCMS_System.Models;

public partial class ServiceRequest
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("unit_id")]
    public int UnitId { get; set; }

    [Column("requested_by")]
    [StringLength(450)]
    public string RequestedBy { get; set; } = null!;

    [Column("provider_id")]
    public int? ProviderId { get; set; }

    [Column("description")]
    [StringLength(500)]
    public string Description { get; set; } = null!;

    [Column("status")]
    [StringLength(50)]
    public string Status { get; set; } = null!;

    [Column("request_date")]
    public DateTime RequestDate { get; set; }

    [Column("completion_date")]
    public DateTime? CompletionDate { get; set; }

    [ForeignKey("ProviderId")]
    [InverseProperty("ServiceRequests")]
    public virtual ServiseProvider? Provider { get; set; }

    [ForeignKey("RequestedBy")]
    [InverseProperty("ServiceRequests")]
    public virtual User RequestedByNavigation { get; set; } = null!;

    [ForeignKey("UnitId")]
    [InverseProperty("ServiceRequests")]
    public virtual Unit Unit { get; set; } = null!;
}
