using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change a Game Center activity localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivitylocalizationupdaterequest"/>
public sealed class GameCenterActivityLocalizationUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required GameCenterActivityLocalizationUpdateRequestData Data { get; set; }
}
