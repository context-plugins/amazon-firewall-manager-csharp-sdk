using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record RouteHasOutOfScopeEndpointViolation
{
    /// <summary>
    /// The ID of the subnet associated with the route that violates the policy scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The VPC ID of the route that violates the policy scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The ID of the route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteTableId")]
    public string? RouteTableId { get; init; }

    /// <summary>
    /// The list of routes that violate the route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ViolatingRoutes")]
    public IReadOnlyList<Route>? ViolatingRoutes { get; init; }

    /// <summary>
    /// The subnet's Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetAvailabilityZone")]
    public string? SubnetAvailabilityZone { get; init; }

    /// <summary>
    /// The ID of the subnet's Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetAvailabilityZoneId")]
    public string? SubnetAvailabilityZoneId { get; init; }

    /// <summary>
    /// The route table associated with the current firewall subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentFirewallSubnetRouteTable")]
    public string? CurrentFirewallSubnetRouteTable { get; init; }

    /// <summary>
    /// The ID of the firewall subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirewallSubnetId")]
    public string? FirewallSubnetId { get; init; }

    /// <summary>
    /// The list of firewall subnet routes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirewallSubnetRoutes")]
    public IReadOnlyList<Route>? FirewallSubnetRoutes { get; init; }

    /// <summary>
    /// The ID of the Internet Gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InternetGatewayId")]
    public string? InternetGatewayId { get; init; }

    /// <summary>
    /// The current route table associated with the Internet Gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentInternetGatewayRouteTable")]
    public string? CurrentInternetGatewayRouteTable { get; init; }

    /// <summary>
    /// The routes in the route table associated with the Internet Gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InternetGatewayRoutes")]
    public IReadOnlyList<Route>? InternetGatewayRoutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RouteHasOutOfScopeEndpointViolation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SubnetId.ValueEquals(other.SubnetId)
            && VpcId.ValueEquals(other.VpcId)
            && RouteTableId.ValueEquals(other.RouteTableId)
            && ViolatingRoutes.ValueEquals(other.ViolatingRoutes)
            && SubnetAvailabilityZone.ValueEquals(other.SubnetAvailabilityZone)
            && SubnetAvailabilityZoneId.ValueEquals(other.SubnetAvailabilityZoneId)
            && CurrentFirewallSubnetRouteTable.ValueEquals(other.CurrentFirewallSubnetRouteTable)
            && FirewallSubnetId.ValueEquals(other.FirewallSubnetId)
            && FirewallSubnetRoutes.ValueEquals(other.FirewallSubnetRoutes)
            && InternetGatewayId.ValueEquals(other.InternetGatewayId)
            && CurrentInternetGatewayRouteTable.ValueEquals(other.CurrentInternetGatewayRouteTable)
            && InternetGatewayRoutes.ValueEquals(other.InternetGatewayRoutes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SubnetId);
        hash.AddValue(VpcId);
        hash.AddValue(RouteTableId);
        hash.AddValue(ViolatingRoutes);
        hash.AddValue(SubnetAvailabilityZone);
        hash.AddValue(SubnetAvailabilityZoneId);
        hash.AddValue(CurrentFirewallSubnetRouteTable);
        hash.AddValue(FirewallSubnetId);
        hash.AddValue(FirewallSubnetRoutes);
        hash.AddValue(InternetGatewayId);
        hash.AddValue(CurrentInternetGatewayRouteTable);
        hash.AddValue(InternetGatewayRoutes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
