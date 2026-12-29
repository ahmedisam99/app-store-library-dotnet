using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What a bundle of a build contains.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/buildbundletype"/>
[JsonConverter(typeof(JsonEnumMemberConverter<BuildBundleType>))]
public enum BuildBundleType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The app.
    /// </summary>
    [EnumMember(Value = "APP")]
    App,

    /// <summary>
    /// An App Clip.
    /// </summary>
    [EnumMember(Value = "APP_CLIP")]
    AppClip,

    /// <summary>
    /// An Apple Watch app.
    /// </summary>
    [EnumMember(Value = "WATCH_APP")]
    WatchApp
}
