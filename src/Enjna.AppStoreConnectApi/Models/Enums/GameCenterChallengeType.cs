using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What the players of a challenge compete on.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallenge/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<GameCenterChallengeType>))]
public enum GameCenterChallengeType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Their scores on a leaderboard.
    /// </summary>
    [EnumMember(Value = "LEADERBOARD")]
    Leaderboard
}
