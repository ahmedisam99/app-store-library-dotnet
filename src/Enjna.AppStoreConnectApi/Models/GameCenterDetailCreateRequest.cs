using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to create a Game Center detail, which enables Game Center for an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterdetailcreaterequest"/>
public sealed class GameCenterDetailCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required GameCenterDetailCreateRequestData Data { get; set; }
}
