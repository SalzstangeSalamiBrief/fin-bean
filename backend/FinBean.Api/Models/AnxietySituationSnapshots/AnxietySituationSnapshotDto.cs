using FinBean.Api.Models.AnxietySituations;
using FinBean.Database.Models;

namespace FinBean.Api.Models.AnxietySituationSnapshots;

public record AnxietySituationSnapshotDto(
    int Id,
    decimal Rating,
    DateTime DateOfOccurrence,
    AnxietySituationDto AnxietySituationDto)
{
    public static AnxietySituationSnapshotDto FromAnxietySituation(AnxietySituationSnapshot input)
    {
        return new AnxietySituationSnapshotDto(input.Id, input.Rating, input.DateOfOccurrence,
            AnxietySituationDto.FromAnxietySituation(input.Situation));
    }
}