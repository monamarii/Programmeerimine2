using Microsoft.EntityFrameworkCore;
namespace Projektijuhtimine.Application.Data.Repositories;
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly ApplicationDbContext Context;
    protected readonly DbSet<T> Set;
    public Repository(ApplicationDbContext context) { Context = context; Set = context.Set<T>(); }
    public IQueryable<T> Query(bool tracking = false) => tracking ? Set : Set.AsNoTracking();
    public async Task<T?> GetByIdAsync(object id, CancellationToken cancellationToken = default) => await Set.FindAsync(new[] { id }, cancellationToken);
    public async Task AddAsync(T entity, CancellationToken cancellationToken = default) => await Set.AddAsync(entity, cancellationToken);
    public void Remove(T entity) => Set.Remove(entity);
}
