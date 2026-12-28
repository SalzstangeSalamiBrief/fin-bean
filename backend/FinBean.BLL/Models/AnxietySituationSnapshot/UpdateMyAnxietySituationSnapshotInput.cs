namespace FinBean.Core.Models.AnxietySituationSnapshot;

public record UpdateMyAnxietySituationSnapshotInput(
    int Id,
    decimal Rating,
    DateOnly DateOfOccurrence,
    int SituationId,
    Guid UserId)
{
    public Database.Models.AnxietySituationSnapshot MergeIntoAnxietySituationSnapshot(
        Database.Models.AnxietySituationSnapshot input)
    {
        input.DateOfOccurrence = DateOfOccurrence;
        input.SituationId = SituationId;
        input.Rating = Rating;
        return input;
    }
}