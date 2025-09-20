using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FCMS_System.Models;

public partial class Expense
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("property_id")]
    public int PropertyId { get; set; }

    [Column("description")]
    [StringLength(500)]
    public string Description { get; set; } = null!;

    [Column("amount", TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    [Column("expense_date")]
    public DateTime ExpenseDate { get; set; }

    [Column("category")]
    [StringLength(100)]
    public string? Category { get; set; }

    [ForeignKey("PropertyId")]
    [InverseProperty("Expenses")]
    public virtual Property Property { get; set; } = null!;
}
