using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record AwsVpcSecurityGroupViolation
{
    /// <summary>
    /// The security group rule that is being evaluated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ViolationTarget")]
    public string? ViolationTarget { get; init; }

    /// <summary>
    /// A description of the security group that violates the policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ViolationTargetDescription")]
    public string? ViolationTargetDescription { get; init; }

    /// <summary>
    /// List of rules specified in the security group of the Firewall Manager policy that partially match the ViolationTarget rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartialMatches")]
    public IReadOnlyList<PartialMatch>? PartialMatches { get; init; }

    /// <summary>
    /// Remediation options for the rule specified in the ViolationTarget.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PossibleSecurityGroupRemediationActions")]
    public IReadOnlyList<SecurityGroupRemediationAction>? PossibleSecurityGroupRemediationActions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AwsVpcSecurityGroupViolation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ViolationTarget.ValueEquals(other.ViolationTarget)
            && ViolationTargetDescription.ValueEquals(other.ViolationTargetDescription)
            && PartialMatches.ValueEquals(other.PartialMatches)
            && PossibleSecurityGroupRemediationActions.ValueEquals(other.PossibleSecurityGroupRemediationActions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ViolationTarget);
        hash.AddValue(ViolationTargetDescription);
        hash.AddValue(PartialMatches);
        hash.AddValue(PossibleSecurityGroupRemediationActions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
