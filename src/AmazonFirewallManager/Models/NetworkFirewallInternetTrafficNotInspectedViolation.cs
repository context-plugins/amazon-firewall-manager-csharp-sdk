using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record NetworkFirewallInternetTrafficNotInspectedViolation
{
    /// <summary>
    /// The subnet ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The subnet Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetAvailabilityZone")]
    public string? SubnetAvailabilityZone { get; init; }

    /// <summary>
    /// Information about the route table ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteTableId")]
    public string? RouteTableId { get; init; }

    /// <summary>
    /// The route or routes that are in violation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ViolatingRoutes")]
    public IReadOnlyList<Route>? ViolatingRoutes { get; init; }

    /// <summary>
    /// Information about whether the route table is used in another Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsRouteTableUsedInDifferentAZ")]
    public bool? IsRouteTableUsedInDifferentAz { get; init; }

    /// <summary>
    /// Information about the subnet route table for the current firewall.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentFirewallSubnetRouteTable")]
    public string? CurrentFirewallSubnetRouteTable { get; init; }

    /// <summary>
    /// The expected endpoint for the current firewall.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpectedFirewallEndpoint")]
    public string? ExpectedFirewallEndpoint { get; init; }

    /// <summary>
    /// The firewall subnet ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirewallSubnetId")]
    public string? FirewallSubnetId { get; init; }

    /// <summary>
    /// The firewall subnet routes that are expected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpectedFirewallSubnetRoutes")]
    public IReadOnlyList<ExpectedRoute>? ExpectedFirewallSubnetRoutes { get; init; }

    /// <summary>
    /// The actual firewall subnet routes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActualFirewallSubnetRoutes")]
    public IReadOnlyList<Route>? ActualFirewallSubnetRoutes { get; init; }

    /// <summary>
    /// The internet gateway ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InternetGatewayId")]
    public string? InternetGatewayId { get; init; }

    /// <summary>
    /// The current route table for the internet gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentInternetGatewayRouteTable")]
    public string? CurrentInternetGatewayRouteTable { get; init; }

    /// <summary>
    /// The internet gateway routes that are expected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpectedInternetGatewayRoutes")]
    public IReadOnlyList<ExpectedRoute>? ExpectedInternetGatewayRoutes { get; init; }

    /// <summary>
    /// The actual internet gateway routes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActualInternetGatewayRoutes")]
    public IReadOnlyList<Route>? ActualInternetGatewayRoutes { get; init; }

    /// <summary>
    /// Information about the VPC ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkFirewallInternetTrafficNotInspectedViolation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SubnetId.ValueEquals(other.SubnetId)
            && SubnetAvailabilityZone.ValueEquals(other.SubnetAvailabilityZone)
            && RouteTableId.ValueEquals(other.RouteTableId)
            && ViolatingRoutes.ValueEquals(other.ViolatingRoutes)
            && IsRouteTableUsedInDifferentAz.ValueEquals(other.IsRouteTableUsedInDifferentAz)
            && CurrentFirewallSubnetRouteTable.ValueEquals(other.CurrentFirewallSubnetRouteTable)
            && ExpectedFirewallEndpoint.ValueEquals(other.ExpectedFirewallEndpoint)
            && FirewallSubnetId.ValueEquals(other.FirewallSubnetId)
            && ExpectedFirewallSubnetRoutes.ValueEquals(other.ExpectedFirewallSubnetRoutes)
            && ActualFirewallSubnetRoutes.ValueEquals(other.ActualFirewallSubnetRoutes)
            && InternetGatewayId.ValueEquals(other.InternetGatewayId)
            && CurrentInternetGatewayRouteTable.ValueEquals(other.CurrentInternetGatewayRouteTable)
            && ExpectedInternetGatewayRoutes.ValueEquals(other.ExpectedInternetGatewayRoutes)
            && ActualInternetGatewayRoutes.ValueEquals(other.ActualInternetGatewayRoutes)
            && VpcId.ValueEquals(other.VpcId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SubnetId);
        hash.AddValue(SubnetAvailabilityZone);
        hash.AddValue(RouteTableId);
        hash.AddValue(ViolatingRoutes);
        hash.AddValue(IsRouteTableUsedInDifferentAz);
        hash.AddValue(CurrentFirewallSubnetRouteTable);
        hash.AddValue(ExpectedFirewallEndpoint);
        hash.AddValue(FirewallSubnetId);
        hash.AddValue(ExpectedFirewallSubnetRoutes);
        hash.AddValue(ActualFirewallSubnetRoutes);
        hash.AddValue(InternetGatewayId);
        hash.AddValue(CurrentInternetGatewayRouteTable);
        hash.AddValue(ExpectedInternetGatewayRoutes);
        hash.AddValue(ActualInternetGatewayRoutes);
        hash.AddValue(VpcId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
