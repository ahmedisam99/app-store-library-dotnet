using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What an Xcode Cloud product is.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciproduct/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CiProductType>))]
public enum CiProductType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// An app.
    /// </summary>
    [EnumMember(Value = "APP")]
    App,

    /// <summary>
    /// A framework. It has no app in App Store Connect.
    /// </summary>
    [EnumMember(Value = "FRAMEWORK")]
    Framework
}
