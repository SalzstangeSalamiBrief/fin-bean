using System.ComponentModel.DataAnnotations;

namespace FinBean.Core.Attributes;

/// <summary>
/// Validates that a value is not the default value of its type (e.g. Guid.Empty, default DateOnly).
/// Useful for non-nullable value types where [Required] cannot detect a missing value.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class NotDefaultAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return false;
        }

        var type = value.GetType();
        return !type.IsValueType || !value.Equals(Activator.CreateInstance(type));
    }

    public override string FormatErrorMessage(string name)
    {
        return $"The field {name} is required.";
    }
}
