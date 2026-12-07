using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// The type of target for the route.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetType>))]
public sealed class TargetType : OpenStringEnum<TargetType>
{
    private TargetType(string value) : base(value)
    {
    }

    public static readonly TargetType Gateway = new("GATEWAY");

    public static readonly TargetType CarrierGateway = new("CARRIER_GATEWAY");

    public static readonly TargetType Instance = new("INSTANCE");

    public static readonly TargetType LocalGateway = new("LOCAL_GATEWAY");

    public static readonly TargetType NatGateway = new("NAT_GATEWAY");

    public static readonly TargetType NetworkInterface = new("NETWORK_INTERFACE");

    public static readonly TargetType VpcEndpoint = new("VPC_ENDPOINT");

    public static readonly TargetType VpcPeeringConnection = new("VPC_PEERING_CONNECTION");

    public static readonly TargetType EgressOnlyInternetGateway = new("EGRESS_ONLY_INTERNET_GATEWAY");

    public static readonly TargetType TransitGateway = new("TRANSIT_GATEWAY");

    public TResult Match<TResult>(Func<TResult> onGateway,
        Func<TResult> onCarrierGateway,
        Func<TResult> onInstance,
        Func<TResult> onLocalGateway,
        Func<TResult> onNatGateway,
        Func<TResult> onNetworkInterface,
        Func<TResult> onVpcEndpoint,
        Func<TResult> onVpcPeeringConnection,
        Func<TResult> onEgressOnlyInternetGateway,
        Func<TResult> onTransitGateway,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Gateway => onGateway(),
            _ when this == CarrierGateway => onCarrierGateway(),
            _ when this == Instance => onInstance(),
            _ when this == LocalGateway => onLocalGateway(),
            _ when this == NatGateway => onNatGateway(),
            _ when this == NetworkInterface => onNetworkInterface(),
            _ when this == VpcEndpoint => onVpcEndpoint(),
            _ when this == VpcPeeringConnection => onVpcPeeringConnection(),
            _ when this == EgressOnlyInternetGateway => onEgressOnlyInternetGateway(),
            _ when this == TransitGateway => onTransitGateway(),
            _ => otherwise(Value)
        };

    public void Match(Action onGateway,
        Action onCarrierGateway,
        Action onInstance,
        Action onLocalGateway,
        Action onNatGateway,
        Action onNetworkInterface,
        Action onVpcEndpoint,
        Action onVpcPeeringConnection,
        Action onEgressOnlyInternetGateway,
        Action onTransitGateway,
        Action<string> otherwise)
    {
        if (this == Gateway) onGateway();
        else if (this == CarrierGateway) onCarrierGateway();
        else if (this == Instance) onInstance();
        else if (this == LocalGateway) onLocalGateway();
        else if (this == NatGateway) onNatGateway();
        else if (this == NetworkInterface) onNetworkInterface();
        else if (this == VpcEndpoint) onVpcEndpoint();
        else if (this == VpcPeeringConnection) onVpcPeeringConnection();
        else if (this == EgressOnlyInternetGateway) onEgressOnlyInternetGateway();
        else if (this == TransitGateway) onTransitGateway();
        else otherwise(Value);
    }
}
