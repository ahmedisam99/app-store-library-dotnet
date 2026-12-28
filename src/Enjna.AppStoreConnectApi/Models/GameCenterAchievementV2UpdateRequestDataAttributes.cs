using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a Game Center achievement.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterachievementv2updaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterAchievementV2UpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The name of the achievement in App Store Connect. Players never see it.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The number of points a player gets for earning the achievement.
    /// </summary>
    [JsonPropertyName("points")]
    public int? Points { get => Get<int?>(); set => Set(value); }

    /// <summary>
    /// Whether players see the achievement before they earn it.
    /// </summary>
    [JsonPropertyName("showBeforeEarned")]
    public bool? ShowBeforeEarned { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether a player can earn the achievement more than once.
    /// </summary>
    [JsonPropertyName("repeatable")]
    public bool? Repeatable { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether the achievement is archived.
    /// </summary>
    [JsonPropertyName("archived")]
    public bool? Archived { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// The key-value pairs that go with the achievement when it is associated with an activity.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("activityProperties")]
    public Dictionary<string, string>? ActivityProperties { get => Get<Dictionary<string, string>?>(); set => Set(value); }
}
