using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// The service that the policy is using to protect the resources. This specifies the type of policy that is created, either an WAF policy, a Shield Advanced policy, or a security group policy. For security group policies, Firewall Manager supports one security group for each common policy and for each content audit policy. This is an adjustable limit that you can increase by contacting Amazon Web Services Support.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Waf = new("WAF");

    public static readonly TypeEnum Wafv2 = new("WAFV2");

    public static readonly TypeEnum ShieldAdvanced = new("SHIELD_ADVANCED");

    public static readonly TypeEnum SecurityGroupsCommon = new("SECURITY_GROUPS_COMMON");

    public static readonly TypeEnum SecurityGroupsContentAudit = new("SECURITY_GROUPS_CONTENT_AUDIT");

    public static readonly TypeEnum SecurityGroupsUsageAudit = new("SECURITY_GROUPS_USAGE_AUDIT");

    public static readonly TypeEnum NetworkFirewall = new("NETWORK_FIREWALL");

    public static readonly TypeEnum DnsFirewall = new("DNS_FIREWALL");

    public static readonly TypeEnum ThirdPartyFirewall = new("THIRD_PARTY_FIREWALL");

    public static readonly TypeEnum ImportNetworkFirewall = new("IMPORT_NETWORK_FIREWALL");

    public static readonly TypeEnum NetworkAclCommon = new("NETWORK_ACL_COMMON");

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
