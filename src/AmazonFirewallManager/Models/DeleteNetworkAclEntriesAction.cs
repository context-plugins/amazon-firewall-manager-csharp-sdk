using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record DeleteNetworkAclEntriesAction
{
    /// <summary>
    /// Brief description of this remediation action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkAclId")]
    public ActionTarget? NetworkAclId { get; init; }

    /// <summary>
    /// Lists the entries that the remediation action would delete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkAclEntriesToBeDeleted")]
    public IReadOnlyList<EntryDescription>? NetworkAclEntriesToBeDeleted { get; init; }

    /// <summary>
    /// Indicates whether it is possible for Firewall Manager to perform this remediation action. A false value indicates that auto remediation is disabled or Firewall Manager is unable to perform the action due to a conflict of some kind.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FMSCanRemediate")]
    public bool? FmsCanRemediate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeleteNetworkAclEntriesAction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && NetworkAclId.ValueEquals(other.NetworkAclId)
            && NetworkAclEntriesToBeDeleted.ValueEquals(other.NetworkAclEntriesToBeDeleted)
            && FmsCanRemediate.ValueEquals(other.FmsCanRemediate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(NetworkAclId);
        hash.AddValue(NetworkAclEntriesToBeDeleted);
        hash.AddValue(FmsCanRemediate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
