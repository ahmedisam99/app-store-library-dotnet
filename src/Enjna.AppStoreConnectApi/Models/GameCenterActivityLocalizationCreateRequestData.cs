using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a Game Center activity localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivitylocalizationcreaterequest/data-data.dictionary"/>
public sealed class GameCenterActivityLocalizationCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterActivityLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterActivityLocalizations";

    /// <summary>
    /// The attributes that describe the Game Center activity localization to create. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required GameCenterActivityLocalizationCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterActivityLocalizationCreateRequestDataRelationships Relationships { get; set; }
}
