using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// The current status for setting a Firewall Manager policy administrators account as an administrator of the third-party firewall tenant. ONBOARDING - The Firewall Manager policy administrator is being designated as a tenant administrator. ONBOARD_COMPLETE - The Firewall Manager policy administrator is designated as a tenant administrator. OFFBOARDING - The Firewall Manager policy administrator is being removed as a tenant administrator. OFFBOARD_COMPLETE - The Firewall Manager policy administrator has been removed as a tenant administrator. NOT_EXIST - The Firewall Manager policy administrator
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ThirdPartyFirewallStatusGetThirdPartyFirewallAssociationStatusResponse>))]
public sealed class ThirdPartyFirewallStatusGetThirdPartyFirewallAssociationStatusResponse : OpenStringEnum<ThirdPartyFirewallStatusGetThirdPartyFirewallAssociationStatusResponse>
{
    private ThirdPartyFirewallStatusGetThirdPartyFirewallAssociationStatusResponse(string value) : base(value)
    {
    }

    public static readonly ThirdPartyFirewallStatusGetThirdPartyFirewallAssociationStatusResponse Onboarding = new(
        "ONBOARDING");

    public static readonly ThirdPartyFirewallStatusGetThirdPartyFirewallAssociationStatusResponse OnboardComplete = new(
        "ONBOARD_COMPLETE");

    public static readonly ThirdPartyFirewallStatusGetThirdPartyFirewallAssociationStatusResponse Offboarding = new(
        "OFFBOARDING");

    public static readonly ThirdPartyFirewallStatusGetThirdPartyFirewallAssociationStatusResponse OffboardComplete = new(
        "OFFBOARD_COMPLETE");

    public static readonly ThirdPartyFirewallStatusGetThirdPartyFirewallAssociationStatusResponse NotExist = new(
        "NOT_EXIST");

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
