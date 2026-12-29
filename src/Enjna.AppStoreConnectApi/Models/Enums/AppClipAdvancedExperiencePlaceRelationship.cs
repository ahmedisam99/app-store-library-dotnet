using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// How your app relates to the place of an advanced App Clip experience, which decides whether
/// Apple Maps shows the App Clip there.
/// </summary>
/// <remarks>
/// Apple lists these values without describing them. According to its help, the App Clip of the
/// official app is approved for the place by itself. For any other, the business has to approve it
/// in Apple Business Connect, or name you as a partner on its website.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperience/attributes-data.dictionary/place-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppClipAdvancedExperiencePlaceRelationship>))]
public enum AppClipAdvancedExperiencePlaceRelationship
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The app is the official one of the place.
    /// </summary>
    [EnumMember(Value = "OWNER")]
    Owner,

    /// <summary>
    /// The business at the place authorized you to offer the App Clip.
    /// </summary>
    [EnumMember(Value = "AUTHORIZED")]
    Authorized,

    /// <summary>
    /// Something else.
    /// </summary>
    [EnumMember(Value = "OTHER")]
    Other
}
