using FinBean.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace FinBean.Database.Repositories;

public class AnxietySituationSnapshotRepository: BaseRepository<AnxietySituationSnapshot>
{
    public  AnxietySituationSnapshotRepository(FinBeanDatabaseContext context): base(context){}

    public async Task<ICollection<AnxietySituationSnapshot>> GetAllByUserId(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.AnxietySituationSnapshots
            .Where(snapshot => snapshot.OwningUserId == userId)
            .Include(snapshot => snapshot.Situation)
            .ToListAsync(cancellationToken);
    }

    public async Task<AnxietySituationSnapshot?> GetByUserIdAndId(Guid userId, int id, CancellationToken cancellationToken = default)
    {
        return await _context.AnxietySituationSnapshots
            .Where(snapshot => snapshot.OwningUserId == userId && snapshot.Id == id)
            .Include(snapshot => snapshot.Situation)
            .FirstOrDefaultAsync(cancellationToken);
    }
}