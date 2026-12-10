using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RentManager.Api.Models;

namespace RentManager.Api.Data;

/// <summary>
/// The central SQL Server database context, including authentication and rental master data.
/// </summary>
public sealed class RentManagerDbContext(
    DbContextOptions<RentManagerDbContext> options)
    : IdentityDbContext<RentManagerUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Owner> Owners => Set<Owner>();
    public DbSet<Building> Buildings => Set<Building>();
    public DbSet<RentalUnit> RentalUnits => Set<RentalUnit>();
    public DbSet<Lessee> Lessees => Set<Lessee>();
    public DbSet<ChartOfAccount> ChartOfAccounts => Set<ChartOfAccount>();
    public DbSet<RentalContract> RentalContracts => Set<RentalContract>();
    public DbSet<RentCharge> RentCharges => Set<RentCharge>();
    public DbSet<RentReceipt> RentReceipts => Set<RentReceipt>();
    public DbSet<ReceiptAllocation> ReceiptAllocations => Set<ReceiptAllocation>();
    public DbSet<RentalInvoice> RentalInvoices => Set<RentalInvoice>();
    public DbSet<UtilityReading> UtilityReadings => Set<UtilityReading>();
    public DbSet<MaintenanceOrder> MaintenanceOrders => Set<MaintenanceOrder>();
    public DbSet<DataIssue> DataIssues => Set<DataIssue>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<RentalInquiry> RentalInquiries => Set<RentalInquiry>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Owner>(entity =>
        {
            entity.HasIndex(x => x.OwnerCode).IsUnique();
            entity.Property(x => x.OwnerCode).HasMaxLength(30).IsRequired();
            entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.PhoneNumber).HasMaxLength(40);
            entity.Property(x => x.Email).HasMaxLength(254);
            entity.Property(x => x.NationalIdOrReference).HasMaxLength(100);
            entity.Property(x => x.Address).HasMaxLength(500);
            entity.Property(x => x.Notes).HasMaxLength(2000);
        });

        builder.Entity<Building>(entity =>
        {
            entity.HasIndex(x => new { x.OwnerId, x.BuildingCode }).IsUnique();
            entity.Property(x => x.BuildingCode).HasMaxLength(30).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Address).HasMaxLength(500);
            entity.Property(x => x.City).HasMaxLength(100);
            entity.Property(x => x.Notes).HasMaxLength(2000);
            entity.HasOne(x => x.Owner).WithMany(x => x.Buildings)
                .HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<RentalUnit>(entity =>
        {
            entity.HasIndex(x => new { x.BuildingId, x.UnitCode }).IsUnique();
            entity.Property(x => x.UnitCode).HasMaxLength(30).IsRequired();
            entity.Property(x => x.Floor).HasMaxLength(30);
            entity.Property(x => x.UnitType).HasMaxLength(80);
            entity.Property(x => x.AreaSquareFeet).HasPrecision(12, 2);
            entity.Property(x => x.DefaultMonthlyRent).HasPrecision(18, 2);
            entity.Property(x => x.SecurityDeposit).HasPrecision(18, 2);
            entity.Property(x => x.Notes).HasMaxLength(2000);
            entity.HasOne(x => x.Building).WithMany(x => x.Units)
                .HasForeignKey(x => x.BuildingId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Lessee>(entity =>
        {
            entity.HasIndex(x => x.LesseeCode).IsUnique();
            entity.Property(x => x.LesseeCode).HasMaxLength(30).IsRequired();
            entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.PhoneNumber).HasMaxLength(40);
            entity.Property(x => x.AlternatePhoneNumber).HasMaxLength(40);
            entity.Property(x => x.Email).HasMaxLength(254);
            entity.Property(x => x.NationalIdOrReference).HasMaxLength(100);
            entity.Property(x => x.Address).HasMaxLength(500);
            entity.Property(x => x.EmergencyContact).HasMaxLength(200);
            entity.Property(x => x.Notes).HasMaxLength(2000);
        });

        builder.Entity<ChartOfAccount>(entity =>
        {
            entity.HasIndex(x => x.AccountCode).IsUnique();
            entity.Property(x => x.AccountCode).HasMaxLength(30).IsRequired();
            entity.Property(x => x.AccountName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.AccountType).HasMaxLength(40).IsRequired();
            entity.HasOne(x => x.ParentAccount).WithMany(x => x.ChildAccounts)
                .HasForeignKey(x => x.ParentAccountId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<RentalContract>(e => { e.HasIndex(x => x.ContractNumber).IsUnique(); e.Property(x => x.ContractNumber).HasMaxLength(40).IsRequired(); e.Property(x => x.MonthlyRent).HasPrecision(18,2); e.Property(x => x.SecurityDeposit).HasPrecision(18,2); e.Property(x => x.Status).HasMaxLength(30).IsRequired(); e.Property(x => x.Terms).HasMaxLength(4000); e.HasOne(x => x.Unit).WithMany().HasForeignKey(x => x.UnitId).OnDelete(DeleteBehavior.Restrict); e.HasOne(x => x.Lessee).WithMany().HasForeignKey(x => x.LesseeId).OnDelete(DeleteBehavior.Restrict); });
        builder.Entity<RentCharge>(e => { e.HasIndex(x => x.ChargeNumber).IsUnique(); e.HasIndex(x => new { x.ContractId, x.BillingPeriod }).IsUnique().HasFilter("[BillingPeriod] IS NOT NULL"); e.Property(x => x.BillingPeriod).HasMaxLength(7); e.Property(x => x.ChargeNumber).HasMaxLength(40).IsRequired(); e.Property(x => x.Description).HasMaxLength(300).IsRequired(); e.Property(x => x.Amount).HasPrecision(18,2); e.Property(x => x.PaidAmount).HasPrecision(18,2); e.Property(x => x.Status).HasMaxLength(30).IsRequired(); e.HasOne(x => x.Contract).WithMany(x => x.Charges).HasForeignKey(x => x.ContractId).OnDelete(DeleteBehavior.Restrict); });
        builder.Entity<RentReceipt>(e => { e.HasIndex(x => x.ReceiptNumber).IsUnique(); e.Property(x => x.ReceiptNumber).HasMaxLength(40).IsRequired(); e.Property(x => x.Amount).HasPrecision(18,2); e.Property(x => x.PaymentMethod).HasMaxLength(30).IsRequired(); e.Property(x => x.ReferenceNumber).HasMaxLength(100); e.Property(x => x.Notes).HasMaxLength(2000); e.HasOne(x => x.Contract).WithMany().HasForeignKey(x => x.ContractId).OnDelete(DeleteBehavior.Restrict); });
        builder.Entity<ReceiptAllocation>(e => { e.Property(x => x.Amount).HasPrecision(18,2); e.HasOne(x => x.Receipt).WithMany(x => x.Allocations).HasForeignKey(x => x.ReceiptId).OnDelete(DeleteBehavior.Restrict); e.HasOne(x => x.RentCharge).WithMany().HasForeignKey(x => x.RentChargeId).OnDelete(DeleteBehavior.Restrict); });
        builder.Entity<RentalInvoice>(e => { e.HasIndex(x => x.InvoiceNumber).IsUnique(); e.Property(x => x.InvoiceNumber).HasMaxLength(40).IsRequired(); e.Property(x => x.Subtotal).HasPrecision(18,2); e.Property(x => x.TaxAmount).HasPrecision(18,2); e.Property(x => x.TotalAmount).HasPrecision(18,2); e.Property(x => x.Status).HasMaxLength(30).IsRequired(); e.HasOne(x => x.Contract).WithMany().HasForeignKey(x => x.ContractId).OnDelete(DeleteBehavior.Restrict); e.HasOne(x => x.RentCharge).WithMany().HasForeignKey(x => x.RentChargeId).OnDelete(DeleteBehavior.Restrict); });
        builder.Entity<UtilityReading>(e => { e.Property(x => x.UtilityType).HasMaxLength(30).IsRequired(); e.Property(x => x.PreviousReading).HasPrecision(18,3); e.Property(x => x.CurrentReading).HasPrecision(18,3); e.Property(x => x.RatePerUnit).HasPrecision(18,4); e.Property(x => x.Amount).HasPrecision(18,2); e.Property(x => x.Notes).HasMaxLength(2000); e.HasOne(x => x.Unit).WithMany().HasForeignKey(x => x.UnitId).OnDelete(DeleteBehavior.Restrict); });
        builder.Entity<MaintenanceOrder>(e => { e.HasIndex(x => x.OrderNumber).IsUnique(); e.Property(x => x.OrderNumber).HasMaxLength(40).IsRequired(); e.Property(x => x.Title).HasMaxLength(200).IsRequired(); e.Property(x => x.Description).HasMaxLength(4000).IsRequired(); e.Property(x => x.Priority).HasMaxLength(20).IsRequired(); e.Property(x => x.Status).HasMaxLength(30).IsRequired(); e.Property(x => x.AssignedTo).HasMaxLength(200); e.Property(x => x.EstimatedCost).HasPrecision(18,2); e.Property(x => x.ActualCost).HasPrecision(18,2); e.HasOne(x => x.Unit).WithMany().HasForeignKey(x => x.UnitId).OnDelete(DeleteBehavior.Restrict); e.HasOne(x => x.Contract).WithMany().HasForeignKey(x => x.ContractId).OnDelete(DeleteBehavior.Restrict); });
        builder.Entity<Expense>(e => { e.HasIndex(x => x.ExpenseNumber).IsUnique(); e.Property(x => x.ExpenseNumber).HasMaxLength(40).IsRequired(); e.Property(x => x.Category).HasMaxLength(100).IsRequired(); e.Property(x => x.Description).HasMaxLength(500).IsRequired(); e.Property(x => x.Vendor).HasMaxLength(200); e.Property(x => x.Amount).HasPrecision(18,2); e.Property(x => x.PaymentMethod).HasMaxLength(30).IsRequired(); e.Property(x => x.ReferenceNumber).HasMaxLength(100); e.HasOne(x => x.Unit).WithMany().HasForeignKey(x => x.UnitId).OnDelete(DeleteBehavior.Restrict); });
        builder.Entity<RentalInquiry>(e => { e.HasIndex(x => x.InquiryNumber).IsUnique(); e.Property(x => x.InquiryNumber).HasMaxLength(40).IsRequired(); e.Property(x => x.ProspectName).HasMaxLength(200).IsRequired(); e.Property(x => x.PhoneNumber).HasMaxLength(40); e.Property(x => x.Email).HasMaxLength(254); e.Property(x => x.Source).HasMaxLength(50).IsRequired(); e.Property(x => x.Status).HasMaxLength(30).IsRequired(); e.Property(x => x.Notes).HasMaxLength(2000); e.HasOne(x => x.Unit).WithMany().HasForeignKey(x => x.UnitId).OnDelete(DeleteBehavior.Restrict); });
        builder.Entity<AuditLog>(e => { e.HasKey(x => x.Id); e.Property(x => x.UserEmail).HasMaxLength(254); e.Property(x => x.HttpMethod).HasMaxLength(10).IsRequired(); e.Property(x => x.RequestPath).HasMaxLength(500).IsRequired(); e.HasIndex(x => x.OccurredAtUtc); });
        builder.Entity<DataIssue>(e => { e.HasIndex(x => x.IssueNumber).IsUnique(); e.Property(x => x.IssueNumber).HasMaxLength(40).IsRequired(); e.Property(x => x.Category).HasMaxLength(50).IsRequired(); e.Property(x => x.Title).HasMaxLength(200).IsRequired(); e.Property(x => x.Description).HasMaxLength(4000).IsRequired(); e.Property(x => x.Priority).HasMaxLength(20).IsRequired(); e.Property(x => x.Status).HasMaxLength(30).IsRequired(); e.Property(x => x.AssignedTo).HasMaxLength(200); });
    }
}
