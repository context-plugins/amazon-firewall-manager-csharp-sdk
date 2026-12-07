using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record InvalidNetworkAclEntriesViolation
{
    /// <summary>
    /// The VPC where the violation was found.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Vpc")]
    public string? Vpc { get; init; }

    /// <summary>
    /// The subnet that's associated with the network ACL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subnet")]
    public string? Subnet { get; init; }

    /// <summary>
    /// The Availability Zone where the network ACL is in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetAvailabilityZone")]
    public string? SubnetAvailabilityZone { get; init; }

    /// <summary>
    /// The network ACL containing the entry violations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentAssociatedNetworkAcl")]
    public string? CurrentAssociatedNetworkAcl { get; init; }

    /// <summary>
    /// Detailed information about the entry violations in the network ACL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntryViolations")]
    public IReadOnlyList<EntryViolation>? EntryViolations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InvalidNetworkAclEntriesViolation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Vpc.ValueEquals(other.Vpc)
            && Subnet.ValueEquals(other.Subnet)
            && SubnetAvailabilityZone.ValueEquals(other.SubnetAvailabilityZone)
            && CurrentAssociatedNetworkAcl.ValueEquals(other.CurrentAssociatedNetworkAcl)
            && EntryViolations.ValueEquals(other.EntryViolations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Vpc);
        hash.AddValue(Subnet);
        hash.AddValue(SubnetAvailabilityZone);
        hash.AddValue(CurrentAssociatedNetworkAcl);
        hash.AddValue(EntryViolations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
