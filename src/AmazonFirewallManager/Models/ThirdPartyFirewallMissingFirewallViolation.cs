using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record ThirdPartyFirewallMissingFirewallViolation
{
    /// <summary>
    /// The ID of the third-party firewall that's causing the violation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ViolationTarget")]
    public string? ViolationTarget { get; init; }

    /// <summary>
    /// The resource ID of the VPC associated with a third-party firewall.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VPC")]
    public string? Vpc { get; init; }

    /// <summary>
    /// The Availability Zone of the third-party firewall that's causing the violation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The reason the resource is causing this violation, if a reason is available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetViolationReason")]
    public string? TargetViolationReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
