using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A unit of measurement.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/xcodemetrics/productdata-data.dictionary/metriccategories-data.dictionary/metrics-data.dictionary/unit-data.dictionary"/>
public sealed class XcodeMetricsProductDataMetricCategoriesMetricsUnit
{
    /// <summary>
    /// The identifier of the unit, such as <c>milliseconds</c>.
    /// </summary>
    [JsonPropertyName("identifier")]
    public string? Identifier { get; set; }

    /// <summary>
    /// The name to show for the unit, such as <c>ms</c>.
    /// </summary>
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }
}
