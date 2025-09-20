using System;
using System.Collections.Generic;
using FCMS_System.Models;
using Microsoft.EntityFrameworkCore;

namespace FCMS_System.Data;

public partial class FCMSDbContext : DbContext
{
    public FCMSDbContext()
    {
    }

    public FCMSDbContext(DbContextOptions<FCMSDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ComplianceRecord> ComplianceRecords { get; set; }

    public virtual DbSet<Expense> Expenses { get; set; }

    public virtual DbSet<Owner> Owners { get; set; }

    public virtual DbSet<OwnerUnit> OwnerUnits { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Property> Properties { get; set; }

    public virtual DbSet<ProviderReceipt> ProviderReceipts { get; set; }

    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RoleClaim> RoleClaims { get; set; }

    public virtual DbSet<SecurityPersonnel> SecurityPersonnel { get; set; }

    public virtual DbSet<ServiceRequest> ServiceRequests { get; set; }

    public virtual DbSet<ServiseProvider> ServiseProviders { get; set; }

    public virtual DbSet<Tenant> Tenants { get; set; }

    public virtual DbSet<Unit> Units { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserClaim> UserClaims { get; set; }

    public virtual DbSet<UserLogin> UserLogins { get; set; }

    public virtual DbSet<UserToken> UserTokens { get; set; }

    public virtual DbSet<Visitor> Visitors { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("name=FCMSConn");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ComplianceRecord>(entity =>
        {
            entity.Property(e => e.ReportDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.AuthorityUser).WithMany(p => p.ComplianceRecords)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ComplianceRecords_User");

            entity.HasOne(d => d.Property).WithMany(p => p.ComplianceRecords)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ComplianceRecords_Property");
        });

        modelBuilder.Entity<Expense>(entity =>
        {
            entity.Property(e => e.ExpenseDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Property).WithMany(p => p.Expenses)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Expenses_Property");
        });

        modelBuilder.Entity<Owner>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.User).WithMany(p => p.Owners)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Owners_User");
        });

        modelBuilder.Entity<OwnerUnit>(entity =>
        {
            entity.HasOne(d => d.Owner).WithMany(p => p.OwnerUnits).HasConstraintName("FK_OwnerUnits_Owner");

            entity.HasOne(d => d.Unit).WithMany(p => p.OwnerUnits).HasConstraintName("FK_OwnerUnits_Unit");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.Property(e => e.PaymentDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Owner).WithMany(p => p.Payments).HasConstraintName("FK_Payments_Owner");

            entity.HasOne(d => d.Tenant).WithMany(p => p.Payments).HasConstraintName("FK_Payments_Tenant");

            entity.HasOne(d => d.Unit).WithMany(p => p.Payments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payments_Unit");
        });

        modelBuilder.Entity<Property>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<ProviderReceipt>(entity =>
        {
            entity.Property(e => e.ReceiptDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Provider).WithMany(p => p.ProviderReceipts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProviderReceipts_Provider");
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.GeneratedByNavigation).WithMany(p => p.Reports)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reports_User");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(e => e.NormalizedName, "RoleNameIndex")
                .IsUnique()
                .HasFilter("([NormalizedName] IS NOT NULL)");
        });

        modelBuilder.Entity<SecurityPersonnel>(entity =>
        {
            entity.HasOne(d => d.User).WithMany(p => p.SecurityPersonnel)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Security_User");
        });

        modelBuilder.Entity<ServiceRequest>(entity =>
        {
            entity.Property(e => e.RequestDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Status).HasDefaultValue("Pending");

            entity.HasOne(d => d.Provider).WithMany(p => p.ServiceRequests).HasConstraintName("FK_ServiceRequests_Provider");

            entity.HasOne(d => d.RequestedByNavigation).WithMany(p => p.ServiceRequests)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ServiceRequests_User");

            entity.HasOne(d => d.Unit).WithMany(p => p.ServiceRequests)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ServiceRequests_Unit");
        });

        modelBuilder.Entity<ServiseProvider>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ServiceProviders");

            entity.HasOne(d => d.User).WithMany(p => p.ServiseProviders)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ServiceProviders_User");
        });

        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Unit).WithMany(p => p.Tenants).HasConstraintName("FK_Tenants_Unit");

            entity.HasOne(d => d.User).WithMany(p => p.Tenants)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tenants_User");
        });

        modelBuilder.Entity<Unit>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Property).WithMany(p => p.Units).HasConstraintName("FK_Units_Property");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.NormalizedUserName, "UserNameIndex")
                .IsUnique()
                .HasFilter("([NormalizedUserName] IS NOT NULL)");

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "UserRole",
                    r => r.HasOne<Role>().WithMany().HasForeignKey("RoleId"),
                    l => l.HasOne<User>().WithMany().HasForeignKey("UserId"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId");
                        j.ToTable("UserRoles");
                        j.HasIndex(new[] { "RoleId" }, "IX_UserRoles_RoleId");
                    });
        });

        modelBuilder.Entity<Visitor>(entity =>
        {
            entity.Property(e => e.CheckIn).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Visitors)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Visitors_User");

            entity.HasOne(d => d.Unit).WithMany(p => p.Visitors).HasConstraintName("FK_Visitors_Unit");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
