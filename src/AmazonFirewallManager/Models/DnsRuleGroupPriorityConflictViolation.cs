using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record DnsRuleGroupPriorityConflictViolation
{
    /// <summary>
    /// Information about the VPC ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ViolationTarget")]
    public string? ViolationTarget { get; init; }

    /// <summary>
    /// A description of the violation that specifies the VPC and the rule group that's already associated with it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ViolationTargetDescription")]
    public string? ViolationTargetDescription { get; init; }

    /// <summary>
    /// The priority setting of the two conflicting rule groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConflictingPriority")]
    public int? ConflictingPriority { get; init; }

    /// <summary>
    /// The ID of the Firewall Manager DNS Firewall policy that was already applied to the VPC. This policy contains the rule group that's already associated with the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConflictingPolicyId")]
    public string? ConflictingPolicyId { get; init; }

    /// <summary>
    /// The priorities of rule groups that are already associated with the VPC. To retry your operation, choose priority settings that aren't in this list for the rule groups in your new DNS Firewall policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnavailablePriorities")]
    public IReadOnlyList<int>? UnavailablePriorities { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DnsRuleGroupPriorityConflictViolation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ViolationTarget.ValueEquals(other.ViolationTarget)
            && ViolationTargetDescription.ValueEquals(other.ViolationTargetDescription)
            && ConflictingPriority.ValueEquals(other.ConflictingPriority)
            && ConflictingPolicyId.ValueEquals(other.ConflictingPolicyId)
            && UnavailablePriorities.ValueEquals(other.UnavailablePriorities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ViolationTarget);
        hash.AddValue(ViolationTargetDescription);
        hash.AddValue(ConflictingPriority);
        hash.AddValue(ConflictingPolicyId);
        hash.AddValue(UnavailablePriorities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
