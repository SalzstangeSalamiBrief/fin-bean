using AnxietySituationSnapshotEntity = FinBean.Database.Models.AnxietySituationSnapshot;

namespace FinBean.Core.Models.AnxietySituationSnapshot;

public record UpdateAnxietySituationSnapshotInput(
    int Id,
    decimal Rating,
    DateTime DateOfOccurrence,
    int SituationId)
{
    public AnxietySituationSnapshotEntity MergeIntoAnxietySituationSnapshot(AnxietySituationSnapshotEntity input)
    {
        input.DateOfOccurrence = DateOfOccurrence;
        input.SituationId = SituationId;
        input.Rating = Rating;
        return input;
    }
}