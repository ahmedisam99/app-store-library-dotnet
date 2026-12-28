using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What a matchmaking rule does, which decides what its expression returns.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingrulecreaterequest/data-data.dictionary/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<GameCenterMatchmakingRuleType>))]
public enum GameCenterMatchmakingRuleType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The rule decides whether two match requests can go together, and returns a Boolean.
    /// </summary>
    [EnumMember(Value = "COMPATIBLE")]
    Compatible,

    /// <summary>
    /// The rule measures how alike two match requests are, and returns a number from <c>0.0</c> to
    /// <c>1.0</c>.
    /// </summary>
    [EnumMember(Value = "DISTANCE")]
    Distance,

    /// <summary>
    /// The rule evaluates all the compatible match requests together, such as to prefer more
    /// players.
    /// </summary>
    [EnumMember(Value = "MATCH")]
    Match,

    /// <summary>
    /// The rule decides whether the players are well assigned to teams, and returns a Boolean.
    /// </summary>
    [EnumMember(Value = "TEAM")]
    Team
}
