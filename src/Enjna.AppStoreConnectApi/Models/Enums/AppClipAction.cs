using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// The verb on the button that opens an App Clip from its App Clip card.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipaction"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppClipAction>))]
public enum AppClipAction
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Open.
    /// </summary>
    [EnumMember(Value = "OPEN")]
    Open,

    /// <summary>
    /// View.
    /// </summary>
    [EnumMember(Value = "VIEW")]
    View,

    /// <summary>
    /// Play.
    /// </summary>
    [EnumMember(Value = "PLAY")]
    Play
}
