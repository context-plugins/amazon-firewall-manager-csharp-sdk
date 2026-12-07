using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record ThirdPartyFirewallFirewallPolicy
{
    /// <summary>
    /// The ID of the specified firewall policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirewallPolicyId")]
    public string? FirewallPolicyId { get; init; }

    /// <summary>
    /// The name of the specified firewall policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirewallPolicyName")]
    public string? FirewallPolicyName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
