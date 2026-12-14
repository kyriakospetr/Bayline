using Blocks.Domain;
using Microsoft.EntityFrameworkCore;

namespace Blocks.EntityFramework;

public interface IRepository<TEntity>
    where TEntity : class, IEntity
{
    /// <summary>
    /// Checks the EF Core Change Tracker (memory) first, queries the database only if not already loaded.
    /// Does not include related navigation properties.
    /// </summary>
    Task<TEntity?> FindByIdAsync(int id, CancellationToken ct = default);
    
    /// <summary>
    /// Always executes a query against the database (bypasses memory cache) and supports overridden Include queries.
    /// </summary>
    Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<TEntity> AddAsync(TEntity entity);
    TEntity Update(TEntity entity);
    void Remove(TEntity entity);
    Task<bool> DeleteByIdAsync(int id);
}

public class Repository<TContext, TEntity> : IRepository<TEntity>
    where TContext : DbContext
    where TEntity : class, IEntity
{
    private readonly TContext _dbContext;
    private readonly DbSet<TEntity> _entity;

    public Repository(TContext dbContext)
    {
        _dbContext = dbContext;
        _entity = _dbContext.Set<TEntity>();
    }
    
    public TContext Context => _dbContext;
    public virtual DbSet<TEntity> Entity => _entity;
    
    protected virtual IQueryable<TEntity> Query => _entity;
    
    public virtual async Task<TEntity?> FindByIdAsync(int id, CancellationToken ct = default)
        => await _entity.FindAsync([id], ct);
    
    public virtual async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await Query.SingleOrDefaultAsync(e => e.Id.Equals(id), ct);
    
    public virtual async Task<TEntity> AddAsync(TEntity entity) =>
        (await _entity.AddAsync(entity)).Entity;

    public virtual TEntity Update(TEntity entity) =>
        _entity.Update(entity).Entity;
    
    public virtual void Remove(TEntity entity) =>
        _entity.Remove(entity);

    public virtual async Task<bool> DeleteByIdAsync(int id)
    {
        var rowsAffected = await _entity
            .Where(e => e.Id == id)
            .ExecuteDeleteAsync();

        return rowsAffected > 0;
    }
    
    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _dbContext.SaveChangesAsync(ct);
}