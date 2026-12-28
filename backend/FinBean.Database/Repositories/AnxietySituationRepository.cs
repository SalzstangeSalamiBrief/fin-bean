using FinBean.Database.Models;

namespace FinBean.Database.Repositories;

public class AnxietySituationRepository : BaseRepository<AnxietySituation>
{
    private AnxietySituationRepository(FinBeanDatabaseContext context) : base(context)
    {
    }
}