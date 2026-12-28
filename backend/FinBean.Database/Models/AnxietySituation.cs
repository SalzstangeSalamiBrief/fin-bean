using System.ComponentModel.DataAnnotations;

namespace FinBean.Database.Models;

public sealed class AnxietySituation : BaseEntity
{
    [Required]
    public string Name { get; set; }

    public ICollection<AnxietySituationSnapshot> AnxietySituationSnapshots { get; set; } =
        new List<AnxietySituationSnapshot>();
}