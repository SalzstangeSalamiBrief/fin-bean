using FinBean.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace FinBean.Database.Repositories;

public class AnxietySituationSnapshotRepository: BaseRepository<AnxietySituationSnapshot>
{
    public  AnxietySituationSnapshotRepository(FinBeanDatabaseContext context): base(context){}

    public async Task<ICollection<AnxietySituationSnapshot>> GetByUserId(Guid userId)
    {
        return await _context.AnxietySituationSnapshots
            .Where(snapshot => snapshot.OwningUserId == userId)
            .ToListAsync();
    }
}