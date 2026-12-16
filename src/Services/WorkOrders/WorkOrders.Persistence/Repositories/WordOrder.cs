using Microsoft.EntityFrameworkCore;
using WorkOrders.Domain.Entities;

namespace WorkOrders.Persistence.Repositories;

public class WordOrder(WorkOrdersDbContext dbContext) : Repository<WorkOrder>(dbContext)
{
    protected override IQueryable<WorkOrder> Query =>
        Entity.Include(w => w.Lines);
}