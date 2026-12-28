using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a Game Center activity localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivitylocalizationupdaterequest/data-data.dictionary"/>
public sealed class GameCenterActivityLocalizationUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterActivityLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterActivityLocalizations";

    /// <summary>
    /// The opaque resource ID of the Game Center activity localization to change. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterActivityLocalizationUpdateRequestDataAttributes? Attributes { get; set; }
}
