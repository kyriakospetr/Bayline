using Blocks.Domain;
using Blocks.EntityFramework;

namespace WorkOrders.Persistence.Repositories;

public class Repository<TEntity>(WorkOrdersDbContext dbContext)
    : Repository<WorkOrdersDbContext, TEntity>(dbContext)
        where TEntity : class, IEntity
{
    
}