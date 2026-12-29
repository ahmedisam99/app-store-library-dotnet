using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to create a Game Center challenge.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallengecreaterequest"/>
public sealed class GameCenterChallengeCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required GameCenterChallengeCreateRequestData Data { get; set; }

    /// <summary>
    /// The version the <c>versions</c> relationship of this request points at. Create the challenge
    /// and its first version in one request by listing the version here.
    /// </summary>
    [JsonPropertyName("included")]
    public GameCenterChallengeVersionInlineCreate[]? Included { get; set; }
}
