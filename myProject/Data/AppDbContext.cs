
using Microsoft.EntityFrameworkCore;

using MedicalEquipment.Models;

namespace MedicalEquipment.Data;

public class AppDbContext : DbContext
{


    public DbSet<EquipmentItem> EquipmentItems { get; set; } = null!;

    public DbSet<Borrower> Borrowers { get; set; } = null!;

    public DbSet<Loan> Loans { get; set; } = null!;

    public DbSet<Branch> Branches { get; set; } = null!;

    public DbSet<MaintenanceRecord> MaintenanceRecords { get; set; } = null!;

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=MedicalEquipmentDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");
    }
}
