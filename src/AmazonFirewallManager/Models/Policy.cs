using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;
using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Models;

public record Policy
{
    /// <summary>
    /// The ID of the Firewall Manager policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyId")]
    public string? PolicyId { get; init; }

    /// <summary>
    /// The name of the Firewall Manager policy.
    /// </summary>
    [JsonPropertyName("PolicyName")]
    public required string PolicyName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for each update to the policy. When issuing a PutPolicy request, the PolicyUpdateToken in the request must match the PolicyUpdateToken of the current policy version. To get the PolicyUpdateToken of the current policy version, use a GetPolicy request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyUpdateToken")]
    public string? PolicyUpdateToken { get; init; }

    [JsonPropertyName("SecurityServicePolicyData")]
    public required SecurityServicePolicyData SecurityServicePolicyData
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of resource protected by or in scope of the policy. This is in the format shown in the Amazon Web Services Resource Types Reference. To apply this policy to multiple resource types, specify a resource type of ResourceTypeList and then specify the resource types in a ResourceTypeList. The following are valid resource types for each Firewall Manager policy type: Amazon Web Services WAF Classic - AWS::ApiGateway::Stage, AWS::CloudFront::Distribution, and AWS::ElasticLoadBalancingV2::LoadBalancer. WAF - AWS::ApiGateway::Stage, AWS::ElasticLoadBalancingV2::LoadBalancer, and AWS::CloudFront
    /// </summary>
    [JsonPropertyName("ResourceType")]
    public required string ResourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of ResourceType objects. Use this only to specify multiple resource types. To specify a single resource type, use ResourceType.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceTypeList")]
    public IReadOnlyList<string>? ResourceTypeList { get; init; }

    /// <summary>
    /// An array of ResourceTag objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceTags")]
    public IReadOnlyList<ResourceTag>? ResourceTags { get; init; }

    /// <summary>
    /// If set to True, resources with the tags that are specified in the ResourceTag array are not in scope of the policy. If set to False, and the ResourceTag array is not null, only resources with the specified tags are in scope of the policy.
    /// </summary>
    [JsonPropertyName("ExcludeResourceTags")]
    public required bool ExcludeResourceTags { get; init; }

    /// <summary>
    /// Indicates if the policy should be automatically applied to new resources.
    /// </summary>
    [JsonPropertyName("RemediationEnabled")]
    public required bool RemediationEnabled { get; init; }

    /// <summary>
    /// Indicates whether Firewall Manager should automatically remove protections from resources that leave the policy scope and clean up resources that Firewall Manager is managing for accounts when those accounts leave policy scope. For example, Firewall Manager will disassociate a Firewall Manager managed web ACL from a protected customer resource when the customer resource leaves policy scope. By default, Firewall Manager doesn't remove protections or delete Firewall Manager managed resources. This option is not available for Shield Advanced or WAF Classic policies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeleteUnusedFMManagedResources")]
    public bool? DeleteUnusedFmManagedResources { get; init; }

    /// <summary>
    /// Specifies the Amazon Web Services account IDs and Organizations organizational units (OUs) to include in the policy. Specifying an OU is the equivalent of specifying all accounts in the OU and in any of its child OUs, including any child OUs and accounts that are added at a later time. You can specify inclusions or exclusions, but not both. If you specify an IncludeMap, Firewall Manager applies the policy to all accounts specified by the IncludeMap, and does not evaluate any ExcludeMap specifications. If you do not specify an IncludeMap, then Firewall Manager applies the policy to all accounts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeMap")]
    public IReadOnlyDictionary<string, JsonElement>? IncludeMap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Specifies the Amazon Web Services account IDs and Organizations organizational units (OUs) to exclude from the policy. Specifying an OU is the equivalent of specifying all accounts in the OU and in any of its child OUs, including any child OUs and accounts that are added at a later time. You can specify inclusions or exclusions, but not both. If you specify an IncludeMap, Firewall Manager applies the policy to all accounts specified by the IncludeMap, and does not evaluate any ExcludeMap specifications. If you do not specify an IncludeMap, then Firewall Manager applies the policy to all accoun
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludeMap")]
    public IReadOnlyDictionary<string, JsonElement>? ExcludeMap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The unique identifiers of the resource sets used by the policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceSetIds")]
    public IReadOnlyList<string>? ResourceSetIds { get; init; }

    /// <summary>
    /// Your description of the Firewall Manager policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyDescription")]
    public string? PolicyDescription { get; init; }

    /// <summary>
    /// Indicates whether the policy is in or out of an admin's policy or Region scope. ACTIVE - The administrator can manage and delete the policy. OUT_OF_ADMIN_SCOPE - The administrator can view the policy, but they can't edit or delete the policy. Existing policy protections stay in place. Any new resources that come into scope of the policy won't be protected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyStatus")]
    public PolicyStatus? PolicyStatus { get; init; }

    /// <summary>
    /// Specifies whether to combine multiple resource tags with AND, so that a resource must have all tags to be included or excluded, or OR, so that a resource must have at least one tag. Default: AND
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceTagLogicalOperator")]
    public ResourceTagLogicalOperator? ResourceTagLogicalOperator { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Policy? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PolicyId.ValueEquals(other.PolicyId)
            && PolicyName.ValueEquals(other.PolicyName)
            && PolicyUpdateToken.ValueEquals(other.PolicyUpdateToken)
            && SecurityServicePolicyData.ValueEquals(other.SecurityServicePolicyData)
            && ResourceType.ValueEquals(other.ResourceType)
            && ResourceTypeList.ValueEquals(other.ResourceTypeList)
            && ResourceTags.ValueEquals(other.ResourceTags)
            && ExcludeResourceTags.ValueEquals(other.ExcludeResourceTags)
            && RemediationEnabled.ValueEquals(other.RemediationEnabled)
            && DeleteUnusedFmManagedResources.ValueEquals(other.DeleteUnusedFmManagedResources)
            && IncludeMap.ValueEquals(other.IncludeMap)
            && ExcludeMap.ValueEquals(other.ExcludeMap)
            && ResourceSetIds.ValueEquals(other.ResourceSetIds)
            && PolicyDescription.ValueEquals(other.PolicyDescription)
            && PolicyStatus.ValueEquals(other.PolicyStatus)
            && ResourceTagLogicalOperator.ValueEquals(other.ResourceTagLogicalOperator)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PolicyId);
        hash.AddValue(PolicyName);
        hash.AddValue(PolicyUpdateToken);
        hash.AddValue(SecurityServicePolicyData);
        hash.AddValue(ResourceType);
        hash.AddValue(ResourceTypeList);
        hash.AddValue(ResourceTags);
        hash.AddValue(ExcludeResourceTags);
        hash.AddValue(RemediationEnabled);
        hash.AddValue(DeleteUnusedFmManagedResources);
        hash.AddValue(IncludeMap);
        hash.AddValue(ExcludeMap);
        hash.AddValue(ResourceSetIds);
        hash.AddValue(PolicyDescription);
        hash.AddValue(PolicyStatus);
        hash.AddValue(ResourceTagLogicalOperator);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
