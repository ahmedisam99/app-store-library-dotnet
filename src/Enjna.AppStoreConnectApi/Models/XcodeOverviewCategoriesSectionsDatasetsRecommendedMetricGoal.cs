using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The value Apple recommends an app aim for on a metric.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/xcodeoverview/categories-data.dictionary/sections-data.dictionary/datasets-data.dictionary/recommendedmetricgoal-data.dictionary"/>
public sealed class XcodeOverviewCategoriesSectionsDatasetsRecommendedMetricGoal
{
    /// <summary>
    /// The recommended value, in the metric's unit.
    /// </summary>
    [JsonPropertyName("value")]
    public double? Value { get; set; }

    /// <summary>
    /// A description of the goal to show to people.
    /// </summary>
    [JsonPropertyName("detail")]
    public string? Detail { get; set; }
}
