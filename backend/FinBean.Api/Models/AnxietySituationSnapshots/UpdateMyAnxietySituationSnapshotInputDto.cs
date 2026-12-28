using FinBean.Core.Models.AnxietySituationSnapshot;

namespace FinBean.Api.Models.AnxietySituationSnapshots;

public record UpdateMyAnxietySituationSnapshotInputDto(
    int Id,
    long Rating,
    DateOnly DateOfOccurrence,
    int SituationId)
{
    public UpdateMyAnxietySituationSnapshotInput ToUpdateMyAnxietySituationSnapshotInput(Guid userId)
    {
        return new UpdateMyAnxietySituationSnapshotInput(Id, Rating, DateOfOccurrence, SituationId, userId);
    }
};