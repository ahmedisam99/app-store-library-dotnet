using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models.Enums;

/// <summary>
/// A customer's role for a product within a group.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/role"/>
[JsonConverter(typeof(JsonEnumMemberConverter<GroupRole>))]
public enum GroupRole
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The customer has a seat in the group but doesn't administer it.
    /// </summary>
    [EnumMember(Value = "NONE")]
    None,

    /// <summary>
    /// The customer administers the group for the product.
    /// </summary>
    [EnumMember(Value = "ADMIN")]
    Admin
}
