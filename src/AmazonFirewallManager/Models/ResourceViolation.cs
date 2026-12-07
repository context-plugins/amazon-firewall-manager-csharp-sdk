using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record ResourceViolation
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwsVPCSecurityGroupViolation")]
    public AwsVpcSecurityGroupViolation? AwsVpcSecurityGroupViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwsEc2NetworkInterfaceViolation")]
    public AwsEc2NetworkInterfaceViolation? AwsEc2NetworkInterfaceViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwsEc2InstanceViolation")]
    public AwsEc2InstanceViolation? AwsEc2InstanceViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkFirewallMissingFirewallViolation")]
    public NetworkFirewallMissingFirewallViolation? NetworkFirewallMissingFirewallViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkFirewallMissingSubnetViolation")]
    public NetworkFirewallMissingSubnetViolation? NetworkFirewallMissingSubnetViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkFirewallMissingExpectedRTViolation")]
    public NetworkFirewallMissingExpectedRtViolation? NetworkFirewallMissingExpectedRtViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkFirewallPolicyModifiedViolation")]
    public NetworkFirewallPolicyModifiedViolation? NetworkFirewallPolicyModifiedViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkFirewallInternetTrafficNotInspectedViolation")]
    public NetworkFirewallInternetTrafficNotInspectedViolation? NetworkFirewallInternetTrafficNotInspectedViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkFirewallInvalidRouteConfigurationViolation")]
    public NetworkFirewallInvalidRouteConfigurationViolation? NetworkFirewallInvalidRouteConfigurationViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkFirewallBlackHoleRouteDetectedViolation")]
    public NetworkFirewallBlackHoleRouteDetectedViolation? NetworkFirewallBlackHoleRouteDetectedViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkFirewallUnexpectedFirewallRoutesViolation")]
    public NetworkFirewallUnexpectedFirewallRoutesViolation? NetworkFirewallUnexpectedFirewallRoutesViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkFirewallUnexpectedGatewayRoutesViolation")]
    public NetworkFirewallUnexpectedGatewayRoutesViolation? NetworkFirewallUnexpectedGatewayRoutesViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkFirewallMissingExpectedRoutesViolation")]
    public NetworkFirewallMissingExpectedRoutesViolation? NetworkFirewallMissingExpectedRoutesViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsRuleGroupPriorityConflictViolation")]
    public DnsRuleGroupPriorityConflictViolation? DnsRuleGroupPriorityConflictViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsDuplicateRuleGroupViolation")]
    public DnsDuplicateRuleGroupViolation? DnsDuplicateRuleGroupViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsRuleGroupLimitExceededViolation")]
    public DnsRuleGroupLimitExceededViolation? DnsRuleGroupLimitExceededViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirewallSubnetIsOutOfScopeViolation")]
    public FirewallSubnetIsOutOfScopeViolation? FirewallSubnetIsOutOfScopeViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteHasOutOfScopeEndpointViolation")]
    public RouteHasOutOfScopeEndpointViolation? RouteHasOutOfScopeEndpointViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThirdPartyFirewallMissingFirewallViolation")]
    public ThirdPartyFirewallMissingFirewallViolation? ThirdPartyFirewallMissingFirewallViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThirdPartyFirewallMissingSubnetViolation")]
    public ThirdPartyFirewallMissingSubnetViolation? ThirdPartyFirewallMissingSubnetViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThirdPartyFirewallMissingExpectedRouteTableViolation")]
    public ThirdPartyFirewallMissingExpectedRouteTableViolation? ThirdPartyFirewallMissingExpectedRouteTableViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirewallSubnetMissingVPCEndpointViolation")]
    public FirewallSubnetMissingVpcEndpointViolation? FirewallSubnetMissingVpcEndpointViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InvalidNetworkAclEntriesViolation")]
    public InvalidNetworkAclEntriesViolation? InvalidNetworkAclEntriesViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PossibleRemediationActions")]
    public PossibleRemediationActions? PossibleRemediationActions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WebACLHasIncompatibleConfigurationViolation")]
    public WebAclHasIncompatibleConfigurationViolation? WebAclHasIncompatibleConfigurationViolation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WebACLHasOutOfScopeResourcesViolation")]
    public WebAclHasOutOfScopeResourcesViolation? WebAclHasOutOfScopeResourcesViolation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
