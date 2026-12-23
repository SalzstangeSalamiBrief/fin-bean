namespace FinBean.Database.Models;

public sealed class AnxietySituationSnapshot
{
    public int Id {get; set; }
    
    public string UserId {get; set; }

    public long Rating {get; set;}

    public int SituationId {get; set;}

    public AnxietySituation Situation {get; set;}
}