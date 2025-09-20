using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FCMS_System.Models;

public partial class ServiseProvider
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("user_id")]
    [StringLength(450)]
    public string UserId { get; set; } = null!;

    [Column("company_name")]
    [StringLength(200)]
    public string CompanyName { get; set; } = null!;

    [Column("service_type")]
    [StringLength(100)]
    public string ServiceType { get; set; } = null!;

    [Column("contact_number")]
    [StringLength(50)]
    public string? ContactNumber { get; set; }

    [InverseProperty("Provider")]
    public virtual ICollection<ProviderReceipt> ProviderReceipts { get; set; } = new List<ProviderReceipt>();

    [InverseProperty("Provider")]
    public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();

    [ForeignKey("UserId")]
    [InverseProperty("ServiseProviders")]
    public virtual User User { get; set; } = null!;
}
