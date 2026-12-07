using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// Specifies whether the entry is managed by Firewall Manager or by a user, and, for Firewall Manager-managed entries, specifies whether the entry is among those that run first in the network ACL or those that run last.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EntryType>))]
public sealed class EntryType : OpenStringEnum<EntryType>
{
    private EntryType(string value) : base(value)
    {
    }

    public static readonly EntryType FmsManagedFirstEntry = new("FMS_MANAGED_FIRST_ENTRY");

    public static readonly EntryType FmsManagedLastEntry = new("FMS_MANAGED_LAST_ENTRY");

    public static readonly EntryType CustomEntry = new("CUSTOM_ENTRY");

    public TResult Match<TResult>(Func<TResult> onFmsManagedFirstEntry,
        Func<TResult> onFmsManagedLastEntry,
        Func<TResult> onCustomEntry,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmsManagedFirstEntry => onFmsManagedFirstEntry(),
            _ when this == FmsManagedLastEntry => onFmsManagedLastEntry(),
            _ when this == CustomEntry => onCustomEntry(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmsManagedFirstEntry,
        Action onFmsManagedLastEntry,
        Action onCustomEntry,
        Action<string> otherwise)
    {
        if (this == FmsManagedFirstEntry) onFmsManagedFirstEntry();
        else if (this == FmsManagedLastEntry) onFmsManagedLastEntry();
        else if (this == CustomEntry) onCustomEntry();
        else otherwise(Value);
    }
}
