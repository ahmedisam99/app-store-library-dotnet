using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// The order a leaderboard ranks scores in.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardv2/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<GameCenterLeaderboardScoreSortType>))]
public enum GameCenterLeaderboardScoreSortType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// From low to high, so the lowest score ranks first.
    /// </summary>
    [EnumMember(Value = "ASC")]
    Asc,

    /// <summary>
    /// From high to low, so the highest score ranks first.
    /// </summary>
    [EnumMember(Value = "DESC")]
    Desc
}
