using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// The kind of review an App Store version goes through.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversion/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppStoreVersionReviewType>))]
public enum AppStoreVersionReviewType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The review for distribution on the App Store.
    /// </summary>
    [EnumMember(Value = "APP_STORE")]
    AppStore,

    /// <summary>
    /// The notarization review, for distribution outside the App Store only.
    /// </summary>
    [EnumMember(Value = "NOTARIZATION")]
    Notarization
}
