using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;
using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Models;

public record EntryViolation
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpectedEntry")]
    public EntryDescription? ExpectedEntry { get; init; }

    /// <summary>
    /// The evaluation location within the ordered list of entries where the ExpectedEntry should be, according to the network ACL policy specifications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpectedEvaluationOrder")]
    public string? ExpectedEvaluationOrder { get; init; }

    /// <summary>
    /// The evaluation location within the ordered list of entries where the ExpectedEntry is currently located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActualEvaluationOrder")]
    public string? ActualEvaluationOrder { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntryAtExpectedEvaluationOrder")]
    public EntryDescription? EntryAtExpectedEvaluationOrder { get; init; }

    /// <summary>
    /// The list of entries that are in conflict with ExpectedEntry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntriesWithConflicts")]
    public IReadOnlyList<EntryDescription>? EntriesWithConflicts { get; init; }

    /// <summary>
    /// Descriptions of the violations that Firewall Manager found for these entries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntryViolationReasons")]
    public IReadOnlyList<EntryViolationReason>? EntryViolationReasons { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EntryViolation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExpectedEntry.ValueEquals(other.ExpectedEntry)
            && ExpectedEvaluationOrder.ValueEquals(other.ExpectedEvaluationOrder)
            && ActualEvaluationOrder.ValueEquals(other.ActualEvaluationOrder)
            && EntryAtExpectedEvaluationOrder.ValueEquals(other.EntryAtExpectedEvaluationOrder)
            && EntriesWithConflicts.ValueEquals(other.EntriesWithConflicts)
            && EntryViolationReasons.ValueEquals(other.EntryViolationReasons)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExpectedEntry);
        hash.AddValue(ExpectedEvaluationOrder);
        hash.AddValue(ActualEvaluationOrder);
        hash.AddValue(EntryAtExpectedEvaluationOrder);
        hash.AddValue(EntriesWithConflicts);
        hash.AddValue(EntryViolationReasons);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
