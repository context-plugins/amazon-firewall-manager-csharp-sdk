using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;
using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Models;

public record EvaluationResult
{
    /// <summary>
    /// Describes an Amazon Web Services account's compliance with the Firewall Manager policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComplianceStatus")]
    public ComplianceStatus? ComplianceStatus { get; init; }

    /// <summary>
    /// The number of resources that are noncompliant with the specified policy. For WAF and Shield Advanced policies, a resource is considered noncompliant if it is not associated with the policy. For security group policies, a resource is considered noncompliant if it doesn't comply with the rules of the policy and remediation is disabled or not possible.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ViolatorCount")]
    public int? ViolatorCount { get; init; }

    /// <summary>
    /// Indicates that over 100 resources are noncompliant with the Firewall Manager policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvaluationLimitExceeded")]
    public bool? EvaluationLimitExceeded { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
