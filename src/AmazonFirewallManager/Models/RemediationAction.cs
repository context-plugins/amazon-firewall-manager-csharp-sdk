using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record RemediationAction
{
    /// <summary>
    /// A description of a remediation action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EC2CreateRouteAction")]
    public Ec2CreateRouteAction? Ec2CreateRouteAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EC2ReplaceRouteAction")]
    public Ec2ReplaceRouteAction? Ec2ReplaceRouteAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EC2DeleteRouteAction")]
    public Ec2DeleteRouteAction? Ec2DeleteRouteAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EC2CopyRouteTableAction")]
    public Ec2CopyRouteTableAction? Ec2CopyRouteTableAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EC2ReplaceRouteTableAssociationAction")]
    public Ec2ReplaceRouteTableAssociationAction? Ec2ReplaceRouteTableAssociationAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EC2AssociateRouteTableAction")]
    public Ec2AssociateRouteTableAction? Ec2AssociateRouteTableAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EC2CreateRouteTableAction")]
    public Ec2CreateRouteTableAction? Ec2CreateRouteTableAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FMSPolicyUpdateFirewallCreationConfigAction")]
    public FmsPolicyUpdateFirewallCreationConfigAction? FmsPolicyUpdateFirewallCreationConfigAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateNetworkAclAction")]
    public CreateNetworkAclAction? CreateNetworkAclAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplaceNetworkAclAssociationAction")]
    public ReplaceNetworkAclAssociationAction? ReplaceNetworkAclAssociationAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateNetworkAclEntriesAction")]
    public CreateNetworkAclEntriesAction? CreateNetworkAclEntriesAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeleteNetworkAclEntriesAction")]
    public DeleteNetworkAclEntriesAction? DeleteNetworkAclEntriesAction { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
