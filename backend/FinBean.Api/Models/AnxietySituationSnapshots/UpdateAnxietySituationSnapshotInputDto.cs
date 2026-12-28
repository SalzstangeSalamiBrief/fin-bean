using FinBean.Core.Models.AnxietySituationSnapshot;

namespace FinBean.Api.Models.AnxietySituationSnapshots;

public record UpdateAnxietySituationSnapshotInputDto(
    int Id,
    long Rating,
    DateOnly DateOfOccurrence,
    int SituationId)
{
    public UpdateAnxietySituationSnapshotInput ToUpdateMyAnxietySituationSnapshotInput()
    {
        return new UpdateAnxietySituationSnapshotInput(Id, Rating, DateOfOccurrence, SituationId);
    }
};