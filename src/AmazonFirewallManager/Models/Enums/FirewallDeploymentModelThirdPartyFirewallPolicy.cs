using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// Defines the deployment model to use for the third-party firewall policy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FirewallDeploymentModelThirdPartyFirewallPolicy>))]
public sealed class FirewallDeploymentModelThirdPartyFirewallPolicy : OpenStringEnum<FirewallDeploymentModelThirdPartyFirewallPolicy>
{
    private FirewallDeploymentModelThirdPartyFirewallPolicy(string value) : base(value)
    {
    }

    public static readonly FirewallDeploymentModelThirdPartyFirewallPolicy Centralized = new("CENTRALIZED");

    public static readonly FirewallDeploymentModelThirdPartyFirewallPolicy Distributed = new("DISTRIBUTED");

    public TResult Match<TResult>(Func<TResult> onCentralized,
        Func<TResult> onDistributed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Centralized => onCentralized(),
            _ when this == Distributed => onDistributed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCentralized, Action onDistributed, Action<string> otherwise)
    {
        if (this == Centralized) onCentralized();
        else if (this == Distributed) onDistributed();
        else otherwise(Value);
    }
}
