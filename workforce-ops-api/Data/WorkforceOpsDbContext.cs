using Microsoft.EntityFrameworkCore;
using workforce_ops_api.Models;

namespace workforce_ops_api.Data;

public sealed class WorkforceOpsDbContext(DbContextOptions<WorkforceOpsDbContext> options)
    : DbContext(options)
{
    public DbSet<ShiftCoverageIncident> Incidents => Set<ShiftCoverageIncident>();
    public DbSet<ShiftSwapRequest> ShiftSwaps => Set<ShiftSwapRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ShiftCoverageIncident>(entity =>
        {
            entity.Property(x => x.Title).HasMaxLength(180);
            entity.Property(x => x.TeamName).HasMaxLength(80);
            entity.Property(x => x.PrimaryAction).HasMaxLength(220);
            entity.Property(x => x.AssignedManager).HasMaxLength(80);
        });

        modelBuilder.Entity<ShiftSwapRequest>(entity =>
        {
            entity.Property(x => x.EmployeeName).HasMaxLength(120);
            entity.Property(x => x.EmployeeId).HasMaxLength(32);
            entity.Property(x => x.OriginalShift).HasMaxLength(120);
            entity.Property(x => x.RequestedShift).HasMaxLength(120);
            entity.Property(x => x.Reason).HasMaxLength(240);
            entity.Property(x => x.ManagerNote).HasMaxLength(240);
            entity.Property(x => x.ApproverName).HasMaxLength(120);
        });
    }
}
