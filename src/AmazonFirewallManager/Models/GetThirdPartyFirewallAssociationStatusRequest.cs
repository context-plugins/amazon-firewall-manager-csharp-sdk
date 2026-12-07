using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;
using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Models;

public record GetThirdPartyFirewallAssociationStatusRequest
{
    /// <summary>
    /// The name of the third-party firewall vendor.
    /// </summary>
    [JsonPropertyName("ThirdPartyFirewall")]
    public required ThirdPartyFirewall ThirdPartyFirewall
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
