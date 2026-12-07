using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// The status of the account that you set as the Firewall Manager default administrator.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoleStatus>))]
public sealed class RoleStatus : OpenStringEnum<RoleStatus>
{
    private RoleStatus(string value) : base(value)
    {
    }

    public static readonly RoleStatus Ready = new("READY");

    public static readonly RoleStatus Creating = new("CREATING");

    public static readonly RoleStatus PendingDeletion = new("PENDING_DELETION");

    public static readonly RoleStatus Deleting = new("DELETING");

    public static readonly RoleStatus Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onReady,
        Func<TResult> onCreating,
        Func<TResult> onPendingDeletion,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ready => onReady(),
            _ when this == Creating => onCreating(),
            _ when this == PendingDeletion => onPendingDeletion(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onReady,
        Action onCreating,
        Action onPendingDeletion,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Ready) onReady();
        else if (this == Creating) onCreating();
        else if (this == PendingDeletion) onPendingDeletion();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
