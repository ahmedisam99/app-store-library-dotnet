namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents a Game Center Detail Players resource: a player of one game,
/// whom you can block from playing it.
/// </summary>
/// <remarks>
/// The resource ID is the player's game-scoped ID, which GameKit calls <c>gamePlayerID</c>.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterdetailplayer"/>
public sealed class GameCenterDetailPlayer : Resource<GameCenterDetailPlayerAttributes>
{
}
