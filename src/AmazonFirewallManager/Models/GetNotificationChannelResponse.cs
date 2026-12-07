using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record GetNotificationChannelResponse
{
    /// <summary>
    /// The SNS topic that records Firewall Manager activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnsTopicArn")]
    public string? SnsTopicArn { get; init; }

    /// <summary>
    /// The IAM role that is used by Firewall Manager to record activity to SNS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnsRoleName")]
    public string? SnsRoleName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
