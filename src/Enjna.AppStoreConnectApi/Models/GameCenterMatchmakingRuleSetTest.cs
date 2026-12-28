namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents a Game Center Matchmaking Rule Set Tests resource: the
/// matches a rule set makes out of sample match requests.
/// </summary>
/// <remarks>
/// Apple's reference requires an ID on this resource, but its example response has none, so don't
/// rely on <c>Id</c>.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingrulesettest"/>
public sealed class GameCenterMatchmakingRuleSetTest : Resource<GameCenterMatchmakingRuleSetTestAttributes>
{
}
