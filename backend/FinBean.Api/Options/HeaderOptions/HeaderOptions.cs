using System.ComponentModel.DataAnnotations;

namespace FinBean.Api.Options.HeaderOptions;

public class HeaderOptions
{
    [Required]
    [RegularExpression("^[A-Za-z0-9-]+$")]
    public string CorrelationIdHeaderName { get; init; } = "X-Correlation-Id";
}