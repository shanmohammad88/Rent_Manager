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
    }
}
