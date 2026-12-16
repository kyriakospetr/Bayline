using Microsoft.EntityFrameworkCore;
using WorkOrders.Domain.Entities;

namespace WorkOrders.Persistence;

public class WorkOrdersDbContext(DbContextOptions<WorkOrdersDbContext> options) : DbContext(options)
{
    #region Entities
    public virtual DbSet<WorkOrder> WorkOrders { get; set; }
    public virtual DbSet<CarPart> CarParts { get; set; }
    public virtual DbSet<WorkOrderLine> WorkOrderLines { get; set; }
    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(WorkOrdersDbContext).Assembly);
    }
}