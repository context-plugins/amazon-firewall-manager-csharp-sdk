using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record NetworkFirewallUnexpectedFirewallRoutesViolation
{
    /// <summary>
    /// The subnet ID for the firewall.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirewallSubnetId")]
    public string? FirewallSubnetId { get; init; }

    /// <summary>
    /// The routes that are in violation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ViolatingRoutes")]
    public IReadOnlyList<Route>? ViolatingRoutes { get; init; }

    /// <summary>
    /// The ID of the route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteTableId")]
    public string? RouteTableId { get; init; }

    /// <summary>
    /// The endpoint of the firewall.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirewallEndpoint")]
    public string? FirewallEndpoint { get; init; }

    /// <summary>
    /// Information about the VPC ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkFirewallUnexpectedFirewallRoutesViolation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FirewallSubnetId.ValueEquals(other.FirewallSubnetId)
            && ViolatingRoutes.ValueEquals(other.ViolatingRoutes)
            && RouteTableId.ValueEquals(other.RouteTableId)
            && FirewallEndpoint.ValueEquals(other.FirewallEndpoint)
            && VpcId.ValueEquals(other.VpcId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FirewallSubnetId);
        hash.AddValue(ViolatingRoutes);
        hash.AddValue(RouteTableId);
        hash.AddValue(FirewallEndpoint);
        hash.AddValue(VpcId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
