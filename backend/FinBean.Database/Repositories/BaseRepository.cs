using FinBean.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace FinBean.Database.Repositories;

public class BaseRepository<T> where T : BaseEntity
{
    protected readonly FinBeanDatabaseContext _context;

    public BaseRepository(FinBeanDatabaseContext context)
    {
        _context = context;
    }

    protected virtual IQueryable<T> Query => _context.Set<T>();

    public async Task<ICollection<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = await Query.AsNoTracking().ToListAsync(cancellationToken);
        return result;
    }

    public async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await Query.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        return result;
    }

    public async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        var entry = _context.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entry.Entity;
    }

    public async Task<IReadOnlyList<T>> AddRangeAsync(IEnumerable<T> entities,
        CancellationToken cancellationToken = default)
    {
        var list = entities.ToList();
        _context.AddRange(list);
        await _context.SaveChangesAsync(cancellationToken);
        return list;
    }

    public async Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        var entry = _context.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entry.Entity;
    }

    public async Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
    {
        _context.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }
}