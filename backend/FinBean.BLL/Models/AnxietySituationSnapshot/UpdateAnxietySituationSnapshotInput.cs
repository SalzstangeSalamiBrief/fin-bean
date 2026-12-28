using AnxietySituationSnapshotEntity = FinBean.Database.Models.AnxietySituationSnapshot;

namespace FinBean.Core.Models.AnxietySituationSnapshot;

public record UpdateAnxietySituationSnapshotInput(
    int Id,
    decimal Rating,
    DateOnly DateOfOccurrence,
    int SituationId)
{
    public AnxietySituationSnapshotEntity MergeIntoAnxietySituationSnapshot(AnxietySituationSnapshotEntity input)
    {
        input.DateOfOccurrence = DateOfOccurrence;
        input.SituationId = SituationId;
        input.Rating = Rating;
        return input;
    }
};