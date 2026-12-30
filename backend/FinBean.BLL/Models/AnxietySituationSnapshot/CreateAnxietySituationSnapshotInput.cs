namespace FinBean.Core.Models.AnxietySituationSnapshot;

public record CreateAnxietySituationSnapshotInput(
    decimal Rating,
    DateTime DateOfOccurence,
    int SituationId,
    Guid UserId)
{
    public Database.Models.AnxietySituationSnapshot ToAnxietySituationSnapshot()
    {
        return new Database.Models.AnxietySituationSnapshot
        {
            Rating = Rating,
            DateOfOccurrence = DateOfOccurence,
            OwningUserId = UserId,
            SituationId = SituationId
        };
    }
}