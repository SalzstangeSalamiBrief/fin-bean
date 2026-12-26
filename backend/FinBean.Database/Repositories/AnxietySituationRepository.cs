using FinBean.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace FinBean.Database.Repositories;

public class AnxietySituationRepository: BaseRepository<AnxietySituation>
{
    AnxietySituationRepository(FinBeanDatabaseContext context): base(context){}   
}