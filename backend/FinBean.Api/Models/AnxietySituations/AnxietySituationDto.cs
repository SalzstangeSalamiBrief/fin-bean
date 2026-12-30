using FinBean.Database.Models;

namespace FinBean.Api.Models.AnxietySituations;
// TODO: HOW TO READ THE LOCALE AND USE IT PROPERLY HERE

public record AnxietySituationDto(int Id, string Name)
{
    public static AnxietySituationDto FromAnxietySituation(AnxietySituation input)
    {
        return new AnxietySituationDto(input.Id, input.EnName);
    }
}