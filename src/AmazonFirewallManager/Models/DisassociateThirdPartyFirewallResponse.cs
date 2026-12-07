using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;
using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Models;

public record DisassociateThirdPartyFirewallResponse
{
    /// <summary>
    /// The current status for the disassociation of a Firewall Manager administrators account with a third-party firewall.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThirdPartyFirewallStatus")]
    public ThirdPartyFirewallStatusDisassociateThirdPartyFirewallResponse? ThirdPartyFirewallStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
