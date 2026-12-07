using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record NetworkAclEntrySet
{
    /// <summary>
    /// The rules that you want to run first in the Firewall Manager managed network ACLs. Provide these in the order in which you want them to run. Firewall Manager will assign the specific rule numbers for you, in the network ACLs that it creates. You must specify at least one first entry or one last entry in any network ACL policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstEntries")]
    public IReadOnlyList<NetworkAclEntry>? FirstEntries { get; init; }

    /// <summary>
    /// Applies only when remediation is enabled for the policy as a whole. Firewall Manager uses this setting when it finds policy violations that involve conflicts between the custom entries and the policy entries. If forced remediation is disabled, Firewall Manager marks the network ACL as noncompliant and does not try to remediate. For more information about the remediation behavior, see Remediation for managed network ACLs in the Firewall Manager Developer Guide.
    /// </summary>
    [JsonPropertyName("ForceRemediateForFirstEntries")]
    public required bool ForceRemediateForFirstEntries { get; init; }

    /// <summary>
    /// The rules that you want to run last in the Firewall Manager managed network ACLs. Provide these in the order in which you want them to run. Firewall Manager will assign the specific rule numbers for you, in the network ACLs that it creates. You must specify at least one first entry or one last entry in any network ACL policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastEntries")]
    public IReadOnlyList<NetworkAclEntry>? LastEntries { get; init; }

    /// <summary>
    /// Applies only when remediation is enabled for the policy as a whole. Firewall Manager uses this setting when it finds policy violations that involve conflicts between the custom entries and the policy entries. If forced remediation is disabled, Firewall Manager marks the network ACL as noncompliant and does not try to remediate. For more information about the remediation behavior, see Remediation for managed network ACLs in the Firewall Manager Developer Guide.
    /// </summary>
    [JsonPropertyName("ForceRemediateForLastEntries")]
    public required bool ForceRemediateForLastEntries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkAclEntrySet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FirstEntries.ValueEquals(other.FirstEntries)
            && ForceRemediateForFirstEntries.ValueEquals(other.ForceRemediateForFirstEntries)
            && LastEntries.ValueEquals(other.LastEntries)
            && ForceRemediateForLastEntries.ValueEquals(other.ForceRemediateForLastEntries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FirstEntries);
        hash.AddValue(ForceRemediateForFirstEntries);
        hash.AddValue(LastEntries);
        hash.AddValue(ForceRemediateForLastEntries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
