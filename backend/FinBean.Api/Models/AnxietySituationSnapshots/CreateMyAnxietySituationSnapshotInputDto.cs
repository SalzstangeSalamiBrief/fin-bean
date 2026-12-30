using System.ComponentModel.DataAnnotations;
using FinBean.Core.Attributes;
using FinBean.Core.Models.AnxietySituationSnapshot;

namespace FinBean.Api.Models.AnxietySituationSnapshots;

// TODOs
// - Input Validation (e. g. Range, Required)
// - Put vs patch => Only want some fields to overwrite
// - Migration
public record CreateMyAnxietySituationSnapshotInputDto(
    [Range(typeof(decimal), "1", "10")]
    [Step(0.5)]
    decimal Rating,
    [NotDefault] DateTime DateOfOccurence,
    [Range(1, int.MaxValue)] int SituationId)
{
    public CreateAnxietySituationSnapshotInput ToCreateAnxietySituationSnapshotInput(Guid userId)
    {
        return new CreateAnxietySituationSnapshotInput(Rating, DateOfOccurence, SituationId, userId);
    }
}