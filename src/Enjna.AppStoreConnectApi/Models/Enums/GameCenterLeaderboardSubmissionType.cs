using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Which of a player's scores a leaderboard keeps.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardv2/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<GameCenterLeaderboardSubmissionType>))]
public enum GameCenterLeaderboardSubmissionType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The player's best score.
    /// </summary>
    [EnumMember(Value = "BEST_SCORE")]
    BestScore,

    /// <summary>
    /// The player's most recent score.
    /// </summary>
    [EnumMember(Value = "MOST_RECENT_SCORE")]
    MostRecentScore
}
