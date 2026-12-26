namespace FinBean.Database.Models;

public sealed class AnxietySituation: BaseEntity
{
    public string Name {get; set;}

    public ICollection<AnxietySituationSnapshot> AnxietySituationSnapshots {get; set;} = new List<AnxietySituationSnapshot>();
}