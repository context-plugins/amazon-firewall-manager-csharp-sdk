using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// Indicates whether the resource set is in or out of an admin's Region scope. ACTIVE - The administrator can manage and delete the resource set. OUT_OF_ADMIN_SCOPE - The administrator can view the resource set, but they can't edit or delete the resource set. Existing protections stay in place. Any new resource that come into scope of the resource set won't be protected.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceSetStatus>))]
public sealed class ResourceSetStatus : OpenStringEnum<ResourceSetStatus>
{
    private ResourceSetStatus(string value) : base(value)
    {
    }

    public static readonly ResourceSetStatus Active = new("ACTIVE");

    public static readonly ResourceSetStatus OutOfAdminScope = new("OUT_OF_ADMIN_SCOPE");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onOutOfAdminScope,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == OutOfAdminScope => onOutOfAdminScope(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onOutOfAdminScope, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == OutOfAdminScope) onOutOfAdminScope();
        else otherwise(Value);
    }
}
