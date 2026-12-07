using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record NetworkFirewallBlackHoleRouteDetectedViolation
{
    /// <summary>
    /// The subnet that has an inactive state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ViolationTarget")]
    public string? ViolationTarget { get; init; }

    /// <summary>
    /// Information about the route table ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteTableId")]
    public string? RouteTableId { get; init; }

    /// <summary>
    /// Information about the VPC ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// Information about the route or routes that are in violation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ViolatingRoutes")]
    public IReadOnlyList<Route>? ViolatingRoutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkFirewallBlackHoleRouteDetectedViolation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ViolationTarget.ValueEquals(other.ViolationTarget)
            && RouteTableId.ValueEquals(other.RouteTableId)
            && VpcId.ValueEquals(other.VpcId)
            && ViolatingRoutes.ValueEquals(other.ViolatingRoutes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ViolationTarget);
        hash.AddValue(RouteTableId);
        hash.AddValue(VpcId);
        hash.AddValue(ViolatingRoutes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
