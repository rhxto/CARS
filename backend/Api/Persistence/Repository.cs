using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Api.Persistence;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly ContestoCarSharing _ctx;
    private readonly DbSet<T> _set;

    public Repository(ContestoCarSharing ctx)
    {
        _ctx = ctx;
        _set = ctx.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _set.FindAsync(new object?[] { id }, ct);

    public async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        => await _set.Where(predicate).ToListAsync(ct);

    public async Task<List<T>> AllAsync(CancellationToken ct = default)
        => await _set.ToListAsync(ct);

    public IQueryable<T> Query() => _set.AsQueryable();

    public async Task AddAsync(T entity, CancellationToken ct = default)
        => await _set.AddAsync(entity, ct);

    public void Remove(T entity) => _set.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _ctx.SaveChangesAsync(ct);
}
