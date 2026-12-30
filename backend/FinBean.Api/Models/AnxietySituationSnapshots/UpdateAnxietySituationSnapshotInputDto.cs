using System.ComponentModel.DataAnnotations;
using FinBean.Core.Attributes;
using FinBean.Core.Models.AnxietySituationSnapshot;

namespace FinBean.Api.Models.AnxietySituationSnapshots;

public record UpdateAnxietySituationSnapshotInputDto(
    [Range(1, int.MaxValue)] int Id,
    [Range(typeof(decimal), "1", "10")]
    [Step(0.5)]
    decimal Rating,
    [NotDefault] DateTime DateOfOccurrence,
    [Range(1, int.MaxValue)] int SituationId)
{
    public UpdateAnxietySituationSnapshotInput ToUpdateMyAnxietySituationSnapshotInput()
    {
        return new UpdateAnxietySituationSnapshotInput(Id, Rating, DateOfOccurrence, SituationId);
    }
}