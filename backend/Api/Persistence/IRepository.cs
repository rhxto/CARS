using System.Linq.Expressions;

namespace Api.Persistence;

/// <summary>
/// Repository generico leggero sopra EF Core. Il DbContext scoped condiviso fa da Unit of Work:
/// più repository nella stessa richiesta condividono il contesto, quindi una sola
/// <see cref="SaveChangesAsync"/> persiste atomicamente tutte le modifiche tracciate.
/// </summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<List<T>> AllAsync(CancellationToken ct = default);
    IQueryable<T> Query();
    Task AddAsync(T entity, CancellationToken ct = default);
    void Remove(T entity);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
