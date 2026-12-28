namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents a Game Center Leaderboard Sets resource: several leaderboards
/// organized as one, such as one for each level of a game. The name and images that players see are
/// in its versions.
/// </summary>
/// <remarks>
/// An app can have 100 leaderboard sets, and a set can have 100 leaderboards. Once an app has a
/// set, every leaderboard you add to the app has to be in one.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetv2"/>
public sealed class GameCenterLeaderboardSetV2 : Resource<GameCenterLeaderboardSetV2Attributes>
{
}
