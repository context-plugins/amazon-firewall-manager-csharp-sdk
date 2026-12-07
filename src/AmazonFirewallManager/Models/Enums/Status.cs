using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// The current status of the request to onboard a member account as an Firewall Manager administrator. ONBOARDING - The account is onboarding to Firewall Manager as an administrator. ONBOARDING_COMPLETE - Firewall Manager The account is onboarded to Firewall Manager as an administrator, and can perform actions on the resources defined in their AdminScope. OFFBOARDING - The account is being removed as an Firewall Manager administrator. OFFBOARDING_COMPLETE - The account has been removed as an Firewall Manager administrator.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Onboarding = new("ONBOARDING");

    public static readonly Status OnboardingComplete = new("ONBOARDING_COMPLETE");

    public static readonly Status Offboarding = new("OFFBOARDING");

    public static readonly Status OffboardingComplete = new("OFFBOARDING_COMPLETE");

    public TResult Match<TResult>(Func<TResult> onOnboarding,
        Func<TResult> onOnboardingComplete,
        Func<TResult> onOffboarding,
        Func<TResult> onOffboardingComplete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Onboarding => onOnboarding(),
            _ when this == OnboardingComplete => onOnboardingComplete(),
            _ when this == Offboarding => onOffboarding(),
            _ when this == OffboardingComplete => onOffboardingComplete(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnboarding,
        Action onOnboardingComplete,
        Action onOffboarding,
        Action onOffboardingComplete,
        Action<string> otherwise)
    {
        if (this == Onboarding) onOnboarding();
        else if (this == OnboardingComplete) onOnboardingComplete();
        else if (this == Offboarding) onOffboarding();
        else if (this == OffboardingComplete) onOffboardingComplete();
        else otherwise(Value);
    }
}
