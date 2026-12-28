using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to create a Game Center achievement, together with its first version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterachievementv2createrequest"/>
public sealed class GameCenterAchievementV2CreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required GameCenterAchievementV2CreateRequestData Data { get; set; }

    /// <summary>
    /// The version the <c>versions</c> relationship of this request points at. Create the
    /// achievement and its first version in one request by listing the version here.
    /// </summary>
    [JsonPropertyName("included")]
    public GameCenterAchievementVersionV2InlineCreate[]? Included { get; set; }
}
