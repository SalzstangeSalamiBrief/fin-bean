namespace FinBean.Database.Models;

public sealed class AnxietySituationSnapshot: BaseEntity
{
    public Guid OwningUserId {get; set; }

    public long Rating {get; set;}

    public int SituationId {get; set;}

    public AnxietySituation Situation {get; set;}
}