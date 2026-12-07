using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record PartialMatch
{
    /// <summary>
    /// The reference rule from the primary security group of the Firewall Manager policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Reference")]
    public string? Reference { get; init; }

    /// <summary>
    /// The violation reason.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetViolationReasons")]
    public IReadOnlyList<string>? TargetViolationReasons { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PartialMatch? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Reference.ValueEquals(other.Reference)
            && TargetViolationReasons.ValueEquals(other.TargetViolationReasons)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Reference);
        hash.AddValue(TargetViolationReasons);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
