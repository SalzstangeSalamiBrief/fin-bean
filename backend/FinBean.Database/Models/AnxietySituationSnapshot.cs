using System.ComponentModel.DataAnnotations;
using FinBean.Core.Attributes;
using Microsoft.EntityFrameworkCore;

namespace FinBean.Database.Models;

public sealed class AnxietySituationSnapshot: BaseEntity, IValidatableObject
{
    [Required]
    public Guid OwningUserId {get; set; }

    [Required]
    [Range(typeof(decimal), "1", "10")]
    [Step(0.5)]
    [Precision(3, 1)]
    public decimal Rating {get; set;}
    
    [Required]
    public DateOnly DateOfOccurrence {get; set;}

    [Required]
    [Range(1, int.MaxValue)]
    public int SituationId {get; set;}

    public AnxietySituation Situation {get; set;}

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (OwningUserId == Guid.Empty)
        {
            yield return new ValidationResult("OwningUserId is required.", [nameof(OwningUserId)]);
        }

        if (DateOfOccurrence == default)
        {
            yield return new ValidationResult("DateOfOccurrence is required.", [nameof(DateOfOccurrence)]);
        }
    }
}