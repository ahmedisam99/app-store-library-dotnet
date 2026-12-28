using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The most placements that each of these groups can hold.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryrefdatum/attributes-data.dictionary/features-data.dictionary/placementpolicies-data.dictionary/grouplimits-data.dictionary"/>
public sealed class AppAssetLibraryRefDatumAttributesFeaturesPlacementPoliciesGroupLimits
{
    /// <summary>
    /// The IDs of the placement groups.
    /// </summary>
    [JsonPropertyName("groupIds")]
    public string[]? GroupIds { get; set; }

    /// <summary>
    /// The most placements each group can hold.
    /// </summary>
    [JsonPropertyName("maxCount")]
    public int? MaxCount { get; set; }
}
