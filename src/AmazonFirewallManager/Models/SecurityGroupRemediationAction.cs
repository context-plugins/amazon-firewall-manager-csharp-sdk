using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;
using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Models;

public record SecurityGroupRemediationAction
{
    /// <summary>
    /// The remediation action that will be performed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemediationActionType")]
    public RemediationActionType? RemediationActionType { get; init; }

    /// <summary>
    /// Brief description of the action that will be performed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemediationResult")]
    public SecurityGroupRuleDescription? RemediationResult { get; init; }

    /// <summary>
    /// Indicates if the current action is the default action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsDefaultAction")]
    public bool? IsDefaultAction { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
