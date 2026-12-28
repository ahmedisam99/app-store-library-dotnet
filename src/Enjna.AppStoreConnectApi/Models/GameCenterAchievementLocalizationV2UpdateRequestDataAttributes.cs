using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a Game Center achievement localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterachievementlocalizationv2updaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterAchievementLocalizationV2UpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The name players see for the achievement.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The description players see before they earn the achievement.
    /// </summary>
    [JsonPropertyName("beforeEarnedDescription")]
    public string? BeforeEarnedDescription { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The description players see after they earn the achievement.
    /// </summary>
    [JsonPropertyName("afterEarnedDescription")]
    public string? AfterEarnedDescription { get => Get<string?>(); set => Set(value); }
}
