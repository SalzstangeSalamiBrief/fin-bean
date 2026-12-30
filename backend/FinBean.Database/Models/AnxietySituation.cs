using System.ComponentModel.DataAnnotations;

namespace FinBean.Database.Models;

public sealed class AnxietySituation : BaseEntity
{
    [Required]
    public string EnName { get; set; } = string.Empty;
    
    [Required]
    public string GerName { get; set; }  = string.Empty;

    public ICollection<AnxietySituationSnapshot> AnxietySituationSnapshots { get; set; } =
        new List<AnxietySituationSnapshot>();
}