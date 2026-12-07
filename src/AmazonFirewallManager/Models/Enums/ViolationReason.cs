using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// The reason that the resource is not protected by the policy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ViolationReason>))]
public sealed class ViolationReason : OpenStringEnum<ViolationReason>
{
    private ViolationReason(string value) : base(value)
    {
    }

    public static readonly ViolationReason WebAclMissingRuleGroup = new("WEB_ACL_MISSING_RULE_GROUP");

    public static readonly ViolationReason ResourceMissingWebAcl = new("RESOURCE_MISSING_WEB_ACL");

    public static readonly ViolationReason ResourceIncorrectWebAcl = new("RESOURCE_INCORRECT_WEB_ACL");

    public static readonly ViolationReason ResourceMissingShieldProtection = new("RESOURCE_MISSING_SHIELD_PROTECTION");

    public static readonly ViolationReason ResourceMissingWebAclOrShieldProtection = new(
        "RESOURCE_MISSING_WEB_ACL_OR_SHIELD_PROTECTION");

    public static readonly ViolationReason ResourceMissingSecurityGroup = new("RESOURCE_MISSING_SECURITY_GROUP");

    public static readonly ViolationReason ResourceViolatesAuditSecurityGroup = new(
        "RESOURCE_VIOLATES_AUDIT_SECURITY_GROUP");

    public static readonly ViolationReason SecurityGroupUnused = new("SECURITY_GROUP_UNUSED");

    public static readonly ViolationReason SecurityGroupRedundant = new("SECURITY_GROUP_REDUNDANT");

    public static readonly ViolationReason FmsCreatedSecurityGroupEdited = new("FMS_CREATED_SECURITY_GROUP_EDITED");

    public static readonly ViolationReason MissingFirewall = new("MISSING_FIREWALL");

    public static readonly ViolationReason MissingFirewallSubnetInAz = new("MISSING_FIREWALL_SUBNET_IN_AZ");

    public static readonly ViolationReason MissingExpectedRouteTable = new("MISSING_EXPECTED_ROUTE_TABLE");

    public static readonly ViolationReason NetworkFirewallPolicyModified = new("NETWORK_FIREWALL_POLICY_MODIFIED");

    public static readonly ViolationReason FirewallSubnetIsOutOfScope = new("FIREWALL_SUBNET_IS_OUT_OF_SCOPE");

    public static readonly ViolationReason InternetGatewayMissingExpectedRoute = new(
        "INTERNET_GATEWAY_MISSING_EXPECTED_ROUTE");

    public static readonly ViolationReason FirewallSubnetMissingExpectedRoute = new(
        "FIREWALL_SUBNET_MISSING_EXPECTED_ROUTE");

    public static readonly ViolationReason UnexpectedFirewallRoutes = new("UNEXPECTED_FIREWALL_ROUTES");

    public static readonly ViolationReason UnexpectedTargetGatewayRoutes = new("UNEXPECTED_TARGET_GATEWAY_ROUTES");

    public static readonly ViolationReason TrafficInspectionCrossesAzBoundary = new(
        "TRAFFIC_INSPECTION_CROSSES_AZ_BOUNDARY");

    public static readonly ViolationReason InvalidRouteConfiguration = new("INVALID_ROUTE_CONFIGURATION");

    public static readonly ViolationReason MissingTargetGateway = new("MISSING_TARGET_GATEWAY");

    public static readonly ViolationReason InternetTrafficNotInspected = new("INTERNET_TRAFFIC_NOT_INSPECTED");

    public static readonly ViolationReason BlackHoleRouteDetected = new("BLACK_HOLE_ROUTE_DETECTED");

    public static readonly ViolationReason BlackHoleRouteDetectedInFirewallSubnet = new(
        "BLACK_HOLE_ROUTE_DETECTED_IN_FIREWALL_SUBNET");

    public static readonly ViolationReason ResourceMissingDnsFirewall = new("RESOURCE_MISSING_DNS_FIREWALL");

    public static readonly ViolationReason RouteHasOutOfScopeEndpoint = new("ROUTE_HAS_OUT_OF_SCOPE_ENDPOINT");

    public static readonly ViolationReason FirewallSubnetMissingVpceEndpoint = new(
        "FIREWALL_SUBNET_MISSING_VPCE_ENDPOINT");

    public static readonly ViolationReason InvalidNetworkAclEntry = new("INVALID_NETWORK_ACL_ENTRY");

    public static readonly ViolationReason WebAclConfigurationOrScopeOfUse = new(
        "WEB_ACL_CONFIGURATION_OR_SCOPE_OF_USE");

    public TResult Match<TResult>(Func<TResult> onWebAclMissingRuleGroup,
        Func<TResult> onResourceMissingWebAcl,
        Func<TResult> onResourceIncorrectWebAcl,
        Func<TResult> onResourceMissingShieldProtection,
        Func<TResult> onResourceMissingWebAclOrShieldProtection,
        Func<TResult> onResourceMissingSecurityGroup,
        Func<TResult> onResourceViolatesAuditSecurityGroup,
        Func<TResult> onSecurityGroupUnused,
        Func<TResult> onSecurityGroupRedundant,
        Func<TResult> onFmsCreatedSecurityGroupEdited,
        Func<TResult> onMissingFirewall,
        Func<TResult> onMissingFirewallSubnetInAz,
        Func<TResult> onMissingExpectedRouteTable,
        Func<TResult> onNetworkFirewallPolicyModified,
        Func<TResult> onFirewallSubnetIsOutOfScope,
        Func<TResult> onInternetGatewayMissingExpectedRoute,
        Func<TResult> onFirewallSubnetMissingExpectedRoute,
        Func<TResult> onUnexpectedFirewallRoutes,
        Func<TResult> onUnexpectedTargetGatewayRoutes,
        Func<TResult> onTrafficInspectionCrossesAzBoundary,
        Func<TResult> onInvalidRouteConfiguration,
        Func<TResult> onMissingTargetGateway,
        Func<TResult> onInternetTrafficNotInspected,
        Func<TResult> onBlackHoleRouteDetected,
        Func<TResult> onBlackHoleRouteDetectedInFirewallSubnet,
        Func<TResult> onResourceMissingDnsFirewall,
        Func<TResult> onRouteHasOutOfScopeEndpoint,
        Func<TResult> onFirewallSubnetMissingVpceEndpoint,
        Func<TResult> onInvalidNetworkAclEntry,
        Func<TResult> onWebAclConfigurationOrScopeOfUse,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == WebAclMissingRuleGroup => onWebAclMissingRuleGroup(),
            _ when this == ResourceMissingWebAcl => onResourceMissingWebAcl(),
            _ when this == ResourceIncorrectWebAcl => onResourceIncorrectWebAcl(),
            _ when this == ResourceMissingShieldProtection => onResourceMissingShieldProtection(),
            _ when this == ResourceMissingWebAclOrShieldProtection => onResourceMissingWebAclOrShieldProtection(),
            _ when this == ResourceMissingSecurityGroup => onResourceMissingSecurityGroup(),
            _ when this == ResourceViolatesAuditSecurityGroup => onResourceViolatesAuditSecurityGroup(),
            _ when this == SecurityGroupUnused => onSecurityGroupUnused(),
            _ when this == SecurityGroupRedundant => onSecurityGroupRedundant(),
            _ when this == FmsCreatedSecurityGroupEdited => onFmsCreatedSecurityGroupEdited(),
            _ when this == MissingFirewall => onMissingFirewall(),
            _ when this == MissingFirewallSubnetInAz => onMissingFirewallSubnetInAz(),
            _ when this == MissingExpectedRouteTable => onMissingExpectedRouteTable(),
            _ when this == NetworkFirewallPolicyModified => onNetworkFirewallPolicyModified(),
            _ when this == FirewallSubnetIsOutOfScope => onFirewallSubnetIsOutOfScope(),
            _ when this == InternetGatewayMissingExpectedRoute => onInternetGatewayMissingExpectedRoute(),
            _ when this == FirewallSubnetMissingExpectedRoute => onFirewallSubnetMissingExpectedRoute(),
            _ when this == UnexpectedFirewallRoutes => onUnexpectedFirewallRoutes(),
            _ when this == UnexpectedTargetGatewayRoutes => onUnexpectedTargetGatewayRoutes(),
            _ when this == TrafficInspectionCrossesAzBoundary => onTrafficInspectionCrossesAzBoundary(),
            _ when this == InvalidRouteConfiguration => onInvalidRouteConfiguration(),
            _ when this == MissingTargetGateway => onMissingTargetGateway(),
            _ when this == InternetTrafficNotInspected => onInternetTrafficNotInspected(),
            _ when this == BlackHoleRouteDetected => onBlackHoleRouteDetected(),
            _ when this == BlackHoleRouteDetectedInFirewallSubnet => onBlackHoleRouteDetectedInFirewallSubnet(),
            _ when this == ResourceMissingDnsFirewall => onResourceMissingDnsFirewall(),
            _ when this == RouteHasOutOfScopeEndpoint => onRouteHasOutOfScopeEndpoint(),
            _ when this == FirewallSubnetMissingVpceEndpoint => onFirewallSubnetMissingVpceEndpoint(),
            _ when this == InvalidNetworkAclEntry => onInvalidNetworkAclEntry(),
            _ when this == WebAclConfigurationOrScopeOfUse => onWebAclConfigurationOrScopeOfUse(),
            _ => otherwise(Value)
        };

    public void Match(Action onWebAclMissingRuleGroup,
        Action onResourceMissingWebAcl,
        Action onResourceIncorrectWebAcl,
        Action onResourceMissingShieldProtection,
        Action onResourceMissingWebAclOrShieldProtection,
        Action onResourceMissingSecurityGroup,
        Action onResourceViolatesAuditSecurityGroup,
        Action onSecurityGroupUnused,
        Action onSecurityGroupRedundant,
        Action onFmsCreatedSecurityGroupEdited,
        Action onMissingFirewall,
        Action onMissingFirewallSubnetInAz,
        Action onMissingExpectedRouteTable,
        Action onNetworkFirewallPolicyModified,
        Action onFirewallSubnetIsOutOfScope,
        Action onInternetGatewayMissingExpectedRoute,
        Action onFirewallSubnetMissingExpectedRoute,
        Action onUnexpectedFirewallRoutes,
        Action onUnexpectedTargetGatewayRoutes,
        Action onTrafficInspectionCrossesAzBoundary,
        Action onInvalidRouteConfiguration,
        Action onMissingTargetGateway,
        Action onInternetTrafficNotInspected,
        Action onBlackHoleRouteDetected,
        Action onBlackHoleRouteDetectedInFirewallSubnet,
        Action onResourceMissingDnsFirewall,
        Action onRouteHasOutOfScopeEndpoint,
        Action onFirewallSubnetMissingVpceEndpoint,
        Action onInvalidNetworkAclEntry,
        Action onWebAclConfigurationOrScopeOfUse,
        Action<string> otherwise)
    {
        if (this == WebAclMissingRuleGroup) onWebAclMissingRuleGroup();
        else if (this == ResourceMissingWebAcl) onResourceMissingWebAcl();
        else if (this == ResourceIncorrectWebAcl) onResourceIncorrectWebAcl();
        else if (this == ResourceMissingShieldProtection) onResourceMissingShieldProtection();
        else if (this == ResourceMissingWebAclOrShieldProtection) onResourceMissingWebAclOrShieldProtection();
        else if (this == ResourceMissingSecurityGroup) onResourceMissingSecurityGroup();
        else if (this == ResourceViolatesAuditSecurityGroup) onResourceViolatesAuditSecurityGroup();
        else if (this == SecurityGroupUnused) onSecurityGroupUnused();
        else if (this == SecurityGroupRedundant) onSecurityGroupRedundant();
        else if (this == FmsCreatedSecurityGroupEdited) onFmsCreatedSecurityGroupEdited();
        else if (this == MissingFirewall) onMissingFirewall();
        else if (this == MissingFirewallSubnetInAz) onMissingFirewallSubnetInAz();
        else if (this == MissingExpectedRouteTable) onMissingExpectedRouteTable();
        else if (this == NetworkFirewallPolicyModified) onNetworkFirewallPolicyModified();
        else if (this == FirewallSubnetIsOutOfScope) onFirewallSubnetIsOutOfScope();
        else if (this == InternetGatewayMissingExpectedRoute) onInternetGatewayMissingExpectedRoute();
        else if (this == FirewallSubnetMissingExpectedRoute) onFirewallSubnetMissingExpectedRoute();
        else if (this == UnexpectedFirewallRoutes) onUnexpectedFirewallRoutes();
        else if (this == UnexpectedTargetGatewayRoutes) onUnexpectedTargetGatewayRoutes();
        else if (this == TrafficInspectionCrossesAzBoundary) onTrafficInspectionCrossesAzBoundary();
        else if (this == InvalidRouteConfiguration) onInvalidRouteConfiguration();
        else if (this == MissingTargetGateway) onMissingTargetGateway();
        else if (this == InternetTrafficNotInspected) onInternetTrafficNotInspected();
        else if (this == BlackHoleRouteDetected) onBlackHoleRouteDetected();
        else if (this == BlackHoleRouteDetectedInFirewallSubnet) onBlackHoleRouteDetectedInFirewallSubnet();
        else if (this == ResourceMissingDnsFirewall) onResourceMissingDnsFirewall();
        else if (this == RouteHasOutOfScopeEndpoint) onRouteHasOutOfScopeEndpoint();
        else if (this == FirewallSubnetMissingVpceEndpoint) onFirewallSubnetMissingVpceEndpoint();
        else if (this == InvalidNetworkAclEntry) onInvalidNetworkAclEntry();
        else if (this == WebAclConfigurationOrScopeOfUse) onWebAclConfigurationOrScopeOfUse();
        else otherwise(Value);
    }
}
