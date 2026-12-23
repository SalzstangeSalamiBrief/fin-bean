namespace FinBean.Database.Models;

public sealed class AnxietySituation
{
    public int Id {get; set;}

    public string Name {get; set;}

    public ICollection<AnxietySituationSnapshot> AnxietySituationSnapshots {get; set;} = new List<AnxietySituationSnapshot>();
}