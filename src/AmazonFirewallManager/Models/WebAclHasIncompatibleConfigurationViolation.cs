using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record WebAclHasIncompatibleConfigurationViolation
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the web ACL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WebACLArn")]
    public string? WebAclArn { get; init; }

    /// <summary>
    /// Information about the problems that Firewall Manager encountered with the web ACL configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
