using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;
using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Models;

public record NetworkFirewallPolicy
{
    /// <summary>
    /// Defines the deployment model to use for the firewall policy. To use a distributed model, set PolicyOption to NULL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirewallDeploymentModel")]
    public FirewallDeploymentModel? FirewallDeploymentModel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
