using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record ActionTarget
{
    /// <summary>
    /// The ID of the remediation target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceId")]
    public string? ResourceId { get; init; }

    /// <summary>
    /// A description of the remediation action target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
