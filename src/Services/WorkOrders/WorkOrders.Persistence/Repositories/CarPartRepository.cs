using WorkOrders.Domain.Entities;

namespace WorkOrders.Persistence.Repositories;

public class CarPartRepository(WorkOrdersDbContext dbContext) : Repository<CarPart>(dbContext)
{
    
}