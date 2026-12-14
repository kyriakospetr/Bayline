using Microsoft.EntityFrameworkCore;

namespace WorkOrders.Persistence;

public class WorkOrdersDbContext : DbContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(WorkOrdersDbContext).Assembly);
    }
}