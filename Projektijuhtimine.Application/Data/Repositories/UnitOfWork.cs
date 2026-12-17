namespace Projektijuhtimine.Application.Data.Repositories;
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private readonly Dictionary<Type, object> _repositories = new();
    public UnitOfWork(ApplicationDbContext context) => _context = context;
    public IRepository<T> Repository<T>() where T : class
    {
        if (!_repositories.TryGetValue(typeof(T), out var repository)) _repositories[typeof(T)] = repository = new Repository<T>(_context);
        return (IRepository<T>)repository;
    }
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => _context.SaveChangesAsync(cancellationToken);
    public void Dispose() => _context.Dispose();
}
