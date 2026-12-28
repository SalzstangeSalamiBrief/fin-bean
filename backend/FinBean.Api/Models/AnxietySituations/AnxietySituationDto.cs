using FinBean.Database.Models;

namespace FinBean.Api.Models.AnxietySituations;

public record AnxietySituationDto(int Id, string Name)
{
    public static AnxietySituationDto FromAnxietySituation(AnxietySituation input)
    {
        return new AnxietySituationDto(input.Id, input.Name);
    }
};