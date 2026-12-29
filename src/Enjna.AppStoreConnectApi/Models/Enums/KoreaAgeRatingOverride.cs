using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// The age rating that the Game Rating and Administration Committee (GRAC) of the Republic of Korea
/// gave an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ageratingdeclaration/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<KoreaAgeRatingOverride>))]
public enum KoreaAgeRatingOverride
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Keep the rating that App Store Connect works out.
    /// </summary>
    [EnumMember(Value = "NONE")]
    None,

    /// <summary>
    /// Suitable for everyone.
    /// </summary>
    [EnumMember(Value = "ALL")]
    All,

    /// <summary>
    /// Rated 12+.
    /// </summary>
    [EnumMember(Value = "TWELVE_PLUS")]
    TwelvePlus,

    /// <summary>
    /// Rated 15+.
    /// </summary>
    [EnumMember(Value = "FIFTEEN_PLUS")]
    FifteenPlus,

    /// <summary>
    /// Rated 19+.
    /// </summary>
    [EnumMember(Value = "NINETEEN_PLUS")]
    NineteenPlus
}
