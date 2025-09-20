using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FCMS_System.Models;

public partial class SecurityPersonnel
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("user_id")]
    [StringLength(450)]
    public string UserId { get; set; } = null!;

    [Column("contact_number")]
    [StringLength(50)]
    public string? ContactNumber { get; set; }

    [Column("shift_start")]
    public DateTime? ShiftStart { get; set; }

    [Column("shift_end")]
    public DateTime? ShiftEnd { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("SecurityPersonnel")]
    public virtual User User { get; set; } = null!;
}
