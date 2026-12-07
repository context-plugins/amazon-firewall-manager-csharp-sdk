using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record NetworkFirewallUnexpectedGatewayRoutesViolation
{
    /// <summary>
    /// Information about the gateway ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GatewayId")]
    public string? GatewayId { get; init; }

    /// <summary>
    /// The routes that are in violation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ViolatingRoutes")]
    public IReadOnlyList<Route>? ViolatingRoutes { get; init; }

    /// <summary>
    /// Information about the route table.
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkFirewallUnexpectedGatewayRoutesViolation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GatewayId.ValueEquals(other.GatewayId)
            && ViolatingRoutes.ValueEquals(other.ViolatingRoutes)
            && RouteTableId.ValueEquals(other.RouteTableId)
            && VpcId.ValueEquals(other.VpcId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GatewayId);
        hash.AddValue(ViolatingRoutes);
        hash.AddValue(RouteTableId);
        hash.AddValue(VpcId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
