using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record NetworkFirewallPolicyModifiedViolation
{
    /// <summary>
    /// The ID of the Network Firewall or VPC resource that's in violation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ViolationTarget")]
    public string? ViolationTarget { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentPolicyDescription")]
    public NetworkFirewallPolicyDescription? CurrentPolicyDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpectedPolicyDescription")]
    public NetworkFirewallPolicyDescription? ExpectedPolicyDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
