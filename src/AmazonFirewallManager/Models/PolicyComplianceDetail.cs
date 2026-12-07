using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record PolicyComplianceDetail
{
    /// <summary>
    /// The Amazon Web Services account that created the Firewall Manager policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyOwner")]
    public string? PolicyOwner { get; init; }

    /// <summary>
    /// The ID of the Firewall Manager policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyId")]
    public string? PolicyId { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemberAccount")]
    public string? MemberAccount { get; init; }

    /// <summary>
    /// An array of resources that aren't protected by the WAF or Shield Advanced policy or that aren't in compliance with the security group policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Violators")]
    public IReadOnlyList<ComplianceViolator>? Violators { get; init; }

    /// <summary>
    /// Indicates if over 100 resources are noncompliant with the Firewall Manager policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvaluationLimitExceeded")]
    public bool? EvaluationLimitExceeded { get; init; }

    /// <summary>
    /// A timestamp that indicates when the returned information should be considered out of date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpiredAt")]
    public DateTimeOffset? ExpiredAt { get; init; }

    /// <summary>
    /// Details about problems with dependent services, such as WAF or Config, and the error message received that indicates the problem with the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IssueInfoMap")]
    public IReadOnlyDictionary<string, string>? IssueInfoMap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PolicyComplianceDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PolicyOwner.ValueEquals(other.PolicyOwner)
            && PolicyId.ValueEquals(other.PolicyId)
            && MemberAccount.ValueEquals(other.MemberAccount)
            && Violators.ValueEquals(other.Violators)
            && EvaluationLimitExceeded.ValueEquals(other.EvaluationLimitExceeded)
            && ExpiredAt.ValueEquals(other.ExpiredAt)
            && IssueInfoMap.ValueEquals(other.IssueInfoMap)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PolicyOwner);
        hash.AddValue(PolicyId);
        hash.AddValue(MemberAccount);
        hash.AddValue(Violators);
        hash.AddValue(EvaluationLimitExceeded);
        hash.AddValue(ExpiredAt);
        hash.AddValue(IssueInfoMap);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
