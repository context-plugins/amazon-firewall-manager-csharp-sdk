using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record ExpectedRoute
{
    /// <summary>
    /// Information about the IPv4 CIDR block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpV4Cidr")]
    public string? IpV4Cidr { get; init; }

    /// <summary>
    /// Information about the ID of the prefix list for the route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrefixListId")]
    public string? PrefixListId { get; init; }

    /// <summary>
    /// Information about the IPv6 CIDR block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpV6Cidr")]
    public string? IpV6Cidr { get; init; }

    /// <summary>
    /// Information about the contributing subnets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContributingSubnets")]
    public IReadOnlyList<string>? ContributingSubnets { get; init; }

    /// <summary>
    /// Information about the allowed targets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowedTargets")]
    public IReadOnlyList<string>? AllowedTargets { get; init; }

    /// <summary>
    /// Information about the route table ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteTableId")]
    public string? RouteTableId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExpectedRoute? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IpV4Cidr.ValueEquals(other.IpV4Cidr)
            && PrefixListId.ValueEquals(other.PrefixListId)
            && IpV6Cidr.ValueEquals(other.IpV6Cidr)
            && ContributingSubnets.ValueEquals(other.ContributingSubnets)
            && AllowedTargets.ValueEquals(other.AllowedTargets)
            && RouteTableId.ValueEquals(other.RouteTableId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IpV4Cidr);
        hash.AddValue(PrefixListId);
        hash.AddValue(IpV6Cidr);
        hash.AddValue(ContributingSubnets);
        hash.AddValue(AllowedTargets);
        hash.AddValue(RouteTableId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
