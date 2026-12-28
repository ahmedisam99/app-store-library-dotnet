using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a Game Center leaderboard localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardlocalizationv2updaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterLeaderboardLocalizationV2UpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The name players see for the leaderboard.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The format scores appear in for this locale, in place of the leaderboard's
    /// <c>defaultFormatter</c>.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("formatterOverride")]
    public GameCenterLeaderboardFormatter? FormatterOverride { get => Get<GameCenterLeaderboardFormatter?>(); set => Set(value); }

    /// <summary>
    /// The unit players see after a score, such as <c>points</c>.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("formatterSuffix")]
    public string? FormatterSuffix { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The unit players see after a score of one, such as <c>point</c>.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("formatterSuffixSingular")]
    public string? FormatterSuffixSingular { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The description players see for the leaderboard.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("description")]
    public string? Description { get => Get<string?>(); set => Set(value); }
}
