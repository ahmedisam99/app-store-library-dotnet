using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Whether the players of an activity play at the same time.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivity/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<GameCenterActivityPlayStyle>))]
public enum GameCenterActivityPlayStyle
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Each player plays in their own time.
    /// </summary>
    [EnumMember(Value = "ASYNCHRONOUS")]
    Asynchronous,

    /// <summary>
    /// The players play at the same time.
    /// </summary>
    [EnumMember(Value = "SYNCHRONOUS")]
    Synchronous
}
