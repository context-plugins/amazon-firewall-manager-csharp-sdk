using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record PolicyComplianceStatus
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
    /// The name of the Firewall Manager policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyName")]
    public string? PolicyName { get; init; }

    /// <summary>
    /// The member account ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemberAccount")]
    public string? MemberAccount { get; init; }

    /// <summary>
    /// An array of EvaluationResult objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvaluationResults")]
    public IReadOnlyList<EvaluationResult>? EvaluationResults { get; init; }

    /// <summary>
    /// Timestamp of the last update to the EvaluationResult objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdated")]
    public DateTimeOffset? LastUpdated { get; init; }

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

    public virtual bool Equals(PolicyComplianceStatus? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PolicyOwner.ValueEquals(other.PolicyOwner)
            && PolicyId.ValueEquals(other.PolicyId)
            && PolicyName.ValueEquals(other.PolicyName)
            && MemberAccount.ValueEquals(other.MemberAccount)
            && EvaluationResults.ValueEquals(other.EvaluationResults)
            && LastUpdated.ValueEquals(other.LastUpdated)
            && IssueInfoMap.ValueEquals(other.IssueInfoMap)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PolicyOwner);
        hash.AddValue(PolicyId);
        hash.AddValue(PolicyName);
        hash.AddValue(MemberAccount);
        hash.AddValue(EvaluationResults);
        hash.AddValue(LastUpdated);
        hash.AddValue(IssueInfoMap);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
