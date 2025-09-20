using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FCMS_System.Models;

public partial class ProviderReceipt
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("provider_id")]
    public int ProviderId { get; set; }

    [Column("job_description")]
    [StringLength(500)]
    public string JobDescription { get; set; } = null!;

    [Column("amount", TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    [Column("receipt_date")]
    public DateTime ReceiptDate { get; set; }

    [ForeignKey("ProviderId")]
    [InverseProperty("ProviderReceipts")]
    public virtual ServiseProvider Provider { get; set; } = null!;
}
