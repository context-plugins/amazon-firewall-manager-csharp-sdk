using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// The name of the third-party firewall vendor.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ThirdPartyFirewall>))]
public sealed class ThirdPartyFirewall : OpenStringEnum<ThirdPartyFirewall>
{
    private ThirdPartyFirewall(string value) : base(value)
    {
    }

    public static readonly ThirdPartyFirewall PaloAltoNetworksCloudNgfw = new("PALO_ALTO_NETWORKS_CLOUD_NGFW");

    public static readonly ThirdPartyFirewall FortigateCloudNativeFirewall = new("FORTIGATE_CLOUD_NATIVE_FIREWALL");

    public TResult Match<TResult>(Func<TResult> onPaloAltoNetworksCloudNgfw,
        Func<TResult> onFortigateCloudNativeFirewall,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PaloAltoNetworksCloudNgfw => onPaloAltoNetworksCloudNgfw(),
            _ when this == FortigateCloudNativeFirewall => onFortigateCloudNativeFirewall(),
            _ => otherwise(Value)
        };

    public void Match(Action onPaloAltoNetworksCloudNgfw,
        Action onFortigateCloudNativeFirewall,
        Action<string> otherwise)
    {
        if (this == PaloAltoNetworksCloudNgfw) onPaloAltoNetworksCloudNgfw();
        else if (this == FortigateCloudNativeFirewall) onFortigateCloudNativeFirewall();
        else otherwise(Value);
    }
}
