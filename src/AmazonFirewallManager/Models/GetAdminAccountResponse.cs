using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;
using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Models;

public record GetAdminAccountResponse
{
    /// <summary>
    /// The account that is set as the Firewall Manager default administrator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdminAccount")]
    public string? AdminAccount { get; init; }

    /// <summary>
    /// The status of the account that you set as the Firewall Manager default administrator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleStatus")]
    public RoleStatus? RoleStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
