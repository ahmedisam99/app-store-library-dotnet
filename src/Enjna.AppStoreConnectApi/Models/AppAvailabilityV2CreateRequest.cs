using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to set where an app is available for the first time.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appavailabilityv2createrequest"/>
public sealed class AppAvailabilityV2CreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppAvailabilityV2CreateRequestData Data { get; set; }

    /// <summary>
    /// The availability in each territory, with the placeholder ID that
    /// <c>territoryAvailabilities</c> refers to it by. This member is required.
    /// </summary>
    [JsonPropertyName("included")]
    public required TerritoryAvailabilityInlineCreate[] Included { get; set; }
}
