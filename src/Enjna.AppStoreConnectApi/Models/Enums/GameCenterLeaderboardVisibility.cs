using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Whether a leaderboard is visible to players.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardv2/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<GameCenterLeaderboardVisibility>))]
public enum GameCenterLeaderboardVisibility
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Every player sees the leaderboard.
    /// </summary>
    [EnumMember(Value = "SHOW_FOR_ALL")]
    ShowForAll,

    /// <summary>
    /// No player sees the leaderboard.
    /// </summary>
    [EnumMember(Value = "HIDE_FOR_ALL")]
    HideForAll
}
