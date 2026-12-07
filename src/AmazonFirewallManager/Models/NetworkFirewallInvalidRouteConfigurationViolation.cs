using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record NetworkFirewallInvalidRouteConfigurationViolation
{
    /// <summary>
    /// The subnets that are affected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AffectedSubnets")]
    public IReadOnlyList<string>? AffectedSubnets { get; init; }

    /// <summary>
    /// The route table ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteTableId")]
    public string? RouteTableId { get; init; }

    /// <summary>
    /// Information about whether the route table is used in another Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsRouteTableUsedInDifferentAZ")]
    public bool? IsRouteTableUsedInDifferentAz { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ViolatingRoute")]
    public Route? ViolatingRoute { get; init; }

    /// <summary>
    /// The subnet route table for the current firewall.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentFirewallSubnetRouteTable")]
    public string? CurrentFirewallSubnetRouteTable { get; init; }

    /// <summary>
    /// The firewall endpoint that's expected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpectedFirewallEndpoint")]
    public string? ExpectedFirewallEndpoint { get; init; }

    /// <summary>
    /// The actual firewall endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActualFirewallEndpoint")]
    public string? ActualFirewallEndpoint { get; init; }

    /// <summary>
    /// The expected subnet ID for the firewall.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpectedFirewallSubnetId")]
    public string? ExpectedFirewallSubnetId { get; init; }

    /// <summary>
    /// The actual subnet ID for the firewall.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActualFirewallSubnetId")]
    public string? ActualFirewallSubnetId { get; init; }

    /// <summary>
    /// The firewall subnet routes that are expected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpectedFirewallSubnetRoutes")]
    public IReadOnlyList<ExpectedRoute>? ExpectedFirewallSubnetRoutes { get; init; }

    /// <summary>
    /// The actual firewall subnet routes that are expected.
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
    /// The route table for the current internet gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentInternetGatewayRouteTable")]
    public string? CurrentInternetGatewayRouteTable { get; init; }

    /// <summary>
    /// The expected routes for the internet gateway.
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

    public virtual bool Equals(NetworkFirewallInvalidRouteConfigurationViolation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AffectedSubnets.ValueEquals(other.AffectedSubnets)
            && RouteTableId.ValueEquals(other.RouteTableId)
            && IsRouteTableUsedInDifferentAz.ValueEquals(other.IsRouteTableUsedInDifferentAz)
            && ViolatingRoute.ValueEquals(other.ViolatingRoute)
            && CurrentFirewallSubnetRouteTable.ValueEquals(other.CurrentFirewallSubnetRouteTable)
            && ExpectedFirewallEndpoint.ValueEquals(other.ExpectedFirewallEndpoint)
            && ActualFirewallEndpoint.ValueEquals(other.ActualFirewallEndpoint)
            && ExpectedFirewallSubnetId.ValueEquals(other.ExpectedFirewallSubnetId)
            && ActualFirewallSubnetId.ValueEquals(other.ActualFirewallSubnetId)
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
        hash.AddValue(AffectedSubnets);
        hash.AddValue(RouteTableId);
        hash.AddValue(IsRouteTableUsedInDifferentAz);
        hash.AddValue(ViolatingRoute);
        hash.AddValue(CurrentFirewallSubnetRouteTable);
        hash.AddValue(ExpectedFirewallEndpoint);
        hash.AddValue(ActualFirewallEndpoint);
        hash.AddValue(ExpectedFirewallSubnetId);
        hash.AddValue(ActualFirewallSubnetId);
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
