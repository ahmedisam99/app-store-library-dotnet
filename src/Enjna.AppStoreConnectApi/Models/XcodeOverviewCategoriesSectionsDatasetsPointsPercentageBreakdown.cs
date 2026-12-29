using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The share of a metric's value that one metric subtype contributes.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/xcodeoverview/categories-data.dictionary/sections-data.dictionary/datasets-data.dictionary/points-data.dictionary/percentagebreakdown-data.dictionary"/>
public sealed class XcodeOverviewCategoriesSectionsDatasetsPointsPercentageBreakdown
{
    /// <summary>
    /// The percentage of the value the subtype contributes.
    /// </summary>
    [JsonPropertyName("value")]
    public double? Value { get; set; }

    /// <summary>
    /// The name of the subtype.
    /// </summary>
    [JsonPropertyName("subSystemLabel")]
    public string? SubSystemLabel { get; set; }

    // The live API's name for it in a performance overview.
    [JsonInclude]
    [JsonPropertyName("label")]
    private string? Label { set => SubSystemLabel ??= value; }
}
