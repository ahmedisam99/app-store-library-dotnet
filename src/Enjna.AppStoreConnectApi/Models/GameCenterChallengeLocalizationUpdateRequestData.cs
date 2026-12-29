using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a Game Center challenge localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallengelocalizationupdaterequest/data-data.dictionary"/>
public sealed class GameCenterChallengeLocalizationUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterChallengeLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterChallengeLocalizations";

    /// <summary>
    /// The opaque resource ID of the Game Center challenge localization to change. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterChallengeLocalizationUpdateRequestDataAttributes? Attributes { get; set; }
}
