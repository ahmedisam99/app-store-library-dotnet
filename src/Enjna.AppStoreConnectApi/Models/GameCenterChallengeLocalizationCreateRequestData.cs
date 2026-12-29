using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a Game Center challenge localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallengelocalizationcreaterequest/data-data.dictionary"/>
public sealed class GameCenterChallengeLocalizationCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterChallengeLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterChallengeLocalizations";

    /// <summary>
    /// The attributes that describe the Game Center challenge localization to create. This member
    /// is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required GameCenterChallengeLocalizationCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterChallengeLocalizationCreateRequestDataRelationships Relationships { get; set; }
}
