using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a Game Center achievement localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterachievementlocalizationv2createrequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterAchievementLocalizationV2CreateRequestDataAttributes
{
    /// <summary>
    /// The locale to write the localization for, such as <c>en-US</c>. This attribute is required.
    /// </summary>
    [JsonPropertyName("locale")]
    public required string Locale { get; set; }

    /// <summary>
    /// The name players see for the achievement. This attribute is required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// The description players see before they earn the achievement. This attribute is required.
    /// </summary>
    [JsonPropertyName("beforeEarnedDescription")]
    public required string BeforeEarnedDescription { get; set; }

    /// <summary>
    /// The description players see after they earn the achievement. This attribute is required.
    /// </summary>
    [JsonPropertyName("afterEarnedDescription")]
    public required string AfterEarnedDescription { get; set; }
}
