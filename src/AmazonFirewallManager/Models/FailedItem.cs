using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;
using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Models;

public record FailedItem
{
    /// <summary>
    /// The univeral resource indicator (URI) of the resource that failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("URI")]
    public string? Uri { get; init; }

    /// <summary>
    /// The reason the resource's association could not be updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Reason")]
    public Reason? Reason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
