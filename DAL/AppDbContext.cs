
using Microsoft.EntityFrameworkCore;
using Entities.Models;

namespace DAL.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<EquipmentItem> EquipmentItems { get; set; } = null!;

    public DbSet<Borrower> Borrowers { get; set; } = null!;

    public DbSet<Loan> Loans { get; set; } = null!;

    public DbSet<Branch> Branches { get; set; } = null!;

    public DbSet<MaintenanceRecord> MaintenanceRecords { get; set; } = null!;
}
