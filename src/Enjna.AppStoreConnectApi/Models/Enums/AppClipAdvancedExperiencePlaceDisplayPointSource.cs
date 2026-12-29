using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// How you got the coordinates of a place.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperience/attributes-data.dictionary/place-data.dictionary/displaypoint-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppClipAdvancedExperiencePlaceDisplayPointSource>))]
public enum AppClipAdvancedExperiencePlaceDisplayPointSource
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// They are calculated, for example from the address.
    /// </summary>
    [EnumMember(Value = "CALCULATED")]
    Calculated,

    /// <summary>
    /// Someone placed the point by hand.
    /// </summary>
    [EnumMember(Value = "MANUALLY_PLACED")]
    ManuallyPlaced
}
