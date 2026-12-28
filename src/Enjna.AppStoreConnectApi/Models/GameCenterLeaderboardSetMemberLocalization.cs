namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents a Game Center Leaderboard Set Member Localizations resource:
/// the name players see in one locale for a leaderboard when it appears in a leaderboard set.
/// </summary>
/// <remarks>
/// Apple deprecated creating and changing these, so you can only read and delete the ones you
/// already have. It points to the localizations of the leaderboard set instead, which
/// <see cref="AppStoreConnectAPIClient.CreateGameCenterLeaderboardSetLocalizationAsync"/> creates.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetmemberlocalization"/>
public sealed class GameCenterLeaderboardSetMemberLocalization : Resource<GameCenterLeaderboardSetMemberLocalizationAttributes>
{
}
