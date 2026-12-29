using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Whether Apple Maps found the place of an advanced App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperience/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppClipAdvancedExperiencePlaceStatus>))]
public enum AppClipAdvancedExperiencePlaceStatus
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Apple Maps is still looking for the place.
    /// </summary>
    [EnumMember(Value = "PENDING")]
    Pending,

    /// <summary>
    /// Apple Maps found the place.
    /// </summary>
    [EnumMember(Value = "MATCHED")]
    Matched,

    /// <summary>
    /// Apple Maps didn't find the place, or doesn't support its location.
    /// </summary>
    [EnumMember(Value = "NO_MATCH")]
    NoMatch
}
