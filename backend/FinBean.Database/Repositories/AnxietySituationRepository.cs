using FinBean.Database.Models;

namespace FinBean.Database.Repositories;

public class AnxietySituationRepository : BaseRepository<AnxietySituation>
{
    public AnxietySituationRepository(FinBeanDatabaseContext context) : base(context)
    {
    }
}