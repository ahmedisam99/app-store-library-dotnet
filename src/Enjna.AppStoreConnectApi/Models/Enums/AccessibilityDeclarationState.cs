using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Whether people see an accessibility declaration on the App Store.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/accessibilitydeclaration/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AccessibilityDeclarationState>))]
public enum AccessibilityDeclarationState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Only your team sees it. You can change it, publish it or delete it.
    /// </summary>
    [EnumMember(Value = "DRAFT")]
    Draft,

    /// <summary>
    /// It is on the App Store. You can't change or delete it.
    /// </summary>
    [EnumMember(Value = "PUBLISHED")]
    Published,

    /// <summary>
    /// You published another one in its place.
    /// </summary>
    [EnumMember(Value = "REPLACED")]
    Replaced
}
