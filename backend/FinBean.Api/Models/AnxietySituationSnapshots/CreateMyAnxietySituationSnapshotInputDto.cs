
using FinBean.Core.Models.AnxietySituationSnapshot;

namespace FinBean.Api.Models.AnxietySituationSnapshots;
// TODOs
// - Input Validation (e. g. Range, Required)
// - Put vs patch => Only want some fields to overwrite
public record CreateMyAnxietySituationSnapshotInputDto(long Rating, DateOnly DateOfOccurence, int SituationId)
{
    public CreateAnxietySituationSnapshotInput ToCreateAnxietySituationSnapshotInput(Guid userId)
    {
        return new CreateAnxietySituationSnapshotInput(Rating, DateOfOccurence, SituationId, userId);
    }
};