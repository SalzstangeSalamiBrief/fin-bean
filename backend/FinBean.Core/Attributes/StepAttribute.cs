using System.ComponentModel.DataAnnotations;

namespace FinBean.Core.Attributes;

/// <summary>
/// Validates that a numeric value is a multiple of the given step size.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class StepAttribute(double step) : ValidationAttribute
{
    private readonly decimal _step = step > 0
        ? (decimal)step
        : throw new ArgumentOutOfRangeException(nameof(step), "Step must be greater than zero.");

    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return true;
        }

        var number = Convert.ToDecimal(value);
        return number % _step == 0;
    }

    public override string FormatErrorMessage(string name)
    {
        return $"The field {name} must be a multiple of {_step}.";
    }
}
