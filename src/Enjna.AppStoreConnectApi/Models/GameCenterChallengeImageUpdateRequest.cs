using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to commit a Game Center challenge image once you finish uploading the
/// file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallengeimageupdaterequest"/>
public sealed class GameCenterChallengeImageUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required GameCenterChallengeImageUpdateRequestData Data { get; set; }
}
