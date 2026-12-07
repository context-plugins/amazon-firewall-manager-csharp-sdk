using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record PutAdminAccountRequest
{
    /// <summary>
    /// The Amazon Web Services account ID to add as an Firewall Manager administrator account. The account must be a member of the organization that was onboarded to Firewall Manager by AssociateAdminAccount. For more information about Organizations, see Managing the Amazon Web Services Accounts in Your Organization.
    /// </summary>
    [JsonPropertyName("AdminAccount")]
    public required string AdminAccount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdminScope")]
    public AdminScope? AdminScope { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
