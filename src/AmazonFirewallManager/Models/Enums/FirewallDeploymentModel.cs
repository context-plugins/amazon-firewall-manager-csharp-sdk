using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// Defines the deployment model to use for the firewall policy. To use a distributed model, set PolicyOption to NULL.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FirewallDeploymentModel>))]
public sealed class FirewallDeploymentModel : OpenStringEnum<FirewallDeploymentModel>
{
    private FirewallDeploymentModel(string value) : base(value)
    {
    }

    public static readonly FirewallDeploymentModel Centralized = new("CENTRALIZED");

    public static readonly FirewallDeploymentModel Distributed = new("DISTRIBUTED");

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
