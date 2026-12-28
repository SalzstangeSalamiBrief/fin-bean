using FinBean.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace FinBean.Database.Repositories;

public class AnxietySituationSnapshotRepository: BaseRepository<AnxietySituationSnapshot>
{
    protected override IQueryable<AnxietySituationSnapshot> Query
        => _context.AnxietySituationSnapshots.Include(s => s.Situation);
    
    public  AnxietySituationSnapshotRepository(FinBeanDatabaseContext context): base(context){}

    public async Task<ICollection<AnxietySituationSnapshot>> GetAllByUserId(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.AnxietySituationSnapshots
            .Where(snapshot => snapshot.OwningUserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<AnxietySituationSnapshot?> GetByUserIdAndId(Guid userId, int id, CancellationToken cancellationToken = default)
    {
        return await _context.AnxietySituationSnapshots
            .Where(snapshot => snapshot.OwningUserId == userId && snapshot.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
    }
}