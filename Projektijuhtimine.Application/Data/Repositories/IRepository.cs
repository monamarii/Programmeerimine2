using System.Linq.Expressions;
namespace Projektijuhtimine.Application.Data.Repositories;
public interface IRepository<T> where T : class
{
    IQueryable<T> Query(bool tracking = false);
    Task<T?> GetByIdAsync(object id, CancellationToken cancellationToken = default);
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    void Remove(T entity);
}
