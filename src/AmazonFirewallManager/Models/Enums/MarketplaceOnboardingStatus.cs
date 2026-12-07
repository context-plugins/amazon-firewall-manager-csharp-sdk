using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// The status for subscribing to the third-party firewall vendor in the Amazon Web Services Marketplace. NO_SUBSCRIPTION - The Firewall Manager policy administrator isn't subscribed to the third-party firewall service in the Amazon Web Services Marketplace. NOT_COMPLETE - The Firewall Manager policy administrator is in the process of subscribing to the third-party firewall service in the Amazon Web Services Marketplace, but doesn't yet have an active subscription. COMPLETE - The Firewall Manager policy administrator has an active subscription to the third-party firewall service in the Amazon Web
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MarketplaceOnboardingStatus>))]
public sealed class MarketplaceOnboardingStatus : OpenStringEnum<MarketplaceOnboardingStatus>
{
    private MarketplaceOnboardingStatus(string value) : base(value)
    {
    }

    public static readonly MarketplaceOnboardingStatus NoSubscription = new("NO_SUBSCRIPTION");

    public static readonly MarketplaceOnboardingStatus NotComplete = new("NOT_COMPLETE");

    public static readonly MarketplaceOnboardingStatus Complete = new("COMPLETE");

    public TResult Match<TResult>(Func<TResult> onNoSubscription,
        Func<TResult> onNotComplete,
        Func<TResult> onComplete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoSubscription => onNoSubscription(),
            _ when this == NotComplete => onNotComplete(),
            _ when this == Complete => onComplete(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoSubscription, Action onNotComplete, Action onComplete, Action<string> otherwise)
    {
        if (this == NoSubscription) onNoSubscription();
        else if (this == NotComplete) onNotComplete();
        else if (this == Complete) onComplete();
        else otherwise(Value);
    }
}
