using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The value Apple recommends an app aim for on a metric. Apple works it out from similar apps, or
/// from the app's own history.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/xcodemetrics/productdata-data.dictionary/metriccategories-data.dictionary/metrics-data.dictionary/datasets-data.dictionary/recommendedmetricgoal-data.dictionary"/>
public sealed class XcodeMetricsProductDataMetricCategoriesMetricsDatasetsRecommendedMetricGoal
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
