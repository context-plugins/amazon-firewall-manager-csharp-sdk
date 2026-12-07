using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// The service that the policy is using to protect the resources. This specifies the type of policy that is created, either an WAF policy, a Shield Advanced policy, or a security group policy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SecurityServiceType>))]
public sealed class SecurityServiceType : OpenStringEnum<SecurityServiceType>
{
    private SecurityServiceType(string value) : base(value)
    {
    }

    public static readonly SecurityServiceType Waf = new("WAF");

    public static readonly SecurityServiceType Wafv2 = new("WAFV2");

    public static readonly SecurityServiceType ShieldAdvanced = new("SHIELD_ADVANCED");

    public static readonly SecurityServiceType SecurityGroupsCommon = new("SECURITY_GROUPS_COMMON");

    public static readonly SecurityServiceType SecurityGroupsContentAudit = new("SECURITY_GROUPS_CONTENT_AUDIT");

    public static readonly SecurityServiceType SecurityGroupsUsageAudit = new("SECURITY_GROUPS_USAGE_AUDIT");

    public static readonly SecurityServiceType NetworkFirewall = new("NETWORK_FIREWALL");

    public static readonly SecurityServiceType DnsFirewall = new("DNS_FIREWALL");

    public static readonly SecurityServiceType ThirdPartyFirewall = new("THIRD_PARTY_FIREWALL");

    public static readonly SecurityServiceType ImportNetworkFirewall = new("IMPORT_NETWORK_FIREWALL");

    public static readonly SecurityServiceType NetworkAclCommon = new("NETWORK_ACL_COMMON");

    public TResult Match<TResult>(Func<TResult> onWaf,
        Func<TResult> onWafv2,
        Func<TResult> onShieldAdvanced,
        Func<TResult> onSecurityGroupsCommon,
        Func<TResult> onSecurityGroupsContentAudit,
        Func<TResult> onSecurityGroupsUsageAudit,
        Func<TResult> onNetworkFirewall,
        Func<TResult> onDnsFirewall,
        Func<TResult> onThirdPartyFirewall,
        Func<TResult> onImportNetworkFirewall,
        Func<TResult> onNetworkAclCommon,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Waf => onWaf(),
            _ when this == Wafv2 => onWafv2(),
            _ when this == ShieldAdvanced => onShieldAdvanced(),
            _ when this == SecurityGroupsCommon => onSecurityGroupsCommon(),
            _ when this == SecurityGroupsContentAudit => onSecurityGroupsContentAudit(),
            _ when this == SecurityGroupsUsageAudit => onSecurityGroupsUsageAudit(),
            _ when this == NetworkFirewall => onNetworkFirewall(),
            _ when this == DnsFirewall => onDnsFirewall(),
            _ when this == ThirdPartyFirewall => onThirdPartyFirewall(),
            _ when this == ImportNetworkFirewall => onImportNetworkFirewall(),
            _ when this == NetworkAclCommon => onNetworkAclCommon(),
            _ => otherwise(Value)
        };

    public void Match(Action onWaf,
        Action onWafv2,
        Action onShieldAdvanced,
        Action onSecurityGroupsCommon,
        Action onSecurityGroupsContentAudit,
        Action onSecurityGroupsUsageAudit,
        Action onNetworkFirewall,
        Action onDnsFirewall,
        Action onThirdPartyFirewall,
        Action onImportNetworkFirewall,
        Action onNetworkAclCommon,
        Action<string> otherwise)
    {
        if (this == Waf) onWaf();
        else if (this == Wafv2) onWafv2();
        else if (this == ShieldAdvanced) onShieldAdvanced();
        else if (this == SecurityGroupsCommon) onSecurityGroupsCommon();
        else if (this == SecurityGroupsContentAudit) onSecurityGroupsContentAudit();
        else if (this == SecurityGroupsUsageAudit) onSecurityGroupsUsageAudit();
        else if (this == NetworkFirewall) onNetworkFirewall();
        else if (this == DnsFirewall) onDnsFirewall();
        else if (this == ThirdPartyFirewall) onThirdPartyFirewall();
        else if (this == ImportNetworkFirewall) onImportNetworkFirewall();
        else if (this == NetworkAclCommon) onNetworkAclCommon();
        else otherwise(Value);
    }
}
