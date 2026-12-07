using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record DnsRuleGroupLimitExceededViolation
{
    /// <summary>
    /// Information about the VPC ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ViolationTarget")]
    public string? ViolationTarget { get; init; }

    /// <summary>
    /// A description of the violation that specifies the rule group and VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ViolationTargetDescription")]
    public string? ViolationTargetDescription { get; init; }

    /// <summary>
    /// The number of rule groups currently associated with the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfRuleGroupsAlreadyAssociated")]
    public int? NumberOfRuleGroupsAlreadyAssociated { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
