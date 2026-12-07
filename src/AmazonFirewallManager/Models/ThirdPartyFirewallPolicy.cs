using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;
using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Models;

public record ThirdPartyFirewallPolicy
{
    /// <summary>
    /// Defines the deployment model to use for the third-party firewall policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirewallDeploymentModel")]
    public FirewallDeploymentModelThirdPartyFirewallPolicy? FirewallDeploymentModel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
