using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// The current status for the disassociation of a Firewall Manager administrators account with a third-party firewall.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ThirdPartyFirewallStatusDisassociateThirdPartyFirewallResponse>))]
public sealed class ThirdPartyFirewallStatusDisassociateThirdPartyFirewallResponse : OpenStringEnum<ThirdPartyFirewallStatusDisassociateThirdPartyFirewallResponse>
{
    private ThirdPartyFirewallStatusDisassociateThirdPartyFirewallResponse(string value) : base(value)
    {
    }

    public static readonly ThirdPartyFirewallStatusDisassociateThirdPartyFirewallResponse Onboarding = new(
        "ONBOARDING");

    public static readonly ThirdPartyFirewallStatusDisassociateThirdPartyFirewallResponse OnboardComplete = new(
        "ONBOARD_COMPLETE");

    public static readonly ThirdPartyFirewallStatusDisassociateThirdPartyFirewallResponse Offboarding = new(
        "OFFBOARDING");

    public static readonly ThirdPartyFirewallStatusDisassociateThirdPartyFirewallResponse OffboardComplete = new(
        "OFFBOARD_COMPLETE");

    public static readonly ThirdPartyFirewallStatusDisassociateThirdPartyFirewallResponse NotExist = new("NOT_EXIST");

    public TResult Match<TResult>(Func<TResult> onOnboarding,
        Func<TResult> onOnboardComplete,
        Func<TResult> onOffboarding,
        Func<TResult> onOffboardComplete,
        Func<TResult> onNotExist,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Onboarding => onOnboarding(),
            _ when this == OnboardComplete => onOnboardComplete(),
            _ when this == Offboarding => onOffboarding(),
            _ when this == OffboardComplete => onOffboardComplete(),
            _ when this == NotExist => onNotExist(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnboarding,
        Action onOnboardComplete,
        Action onOffboarding,
        Action onOffboardComplete,
        Action onNotExist,
        Action<string> otherwise)
    {
        if (this == Onboarding) onOnboarding();
        else if (this == OnboardComplete) onOnboardComplete();
        else if (this == Offboarding) onOffboarding();
        else if (this == OffboardComplete) onOffboardComplete();
        else if (this == NotExist) onNotExist();
        else otherwise(Value);
    }
}
