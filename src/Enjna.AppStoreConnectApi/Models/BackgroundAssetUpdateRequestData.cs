using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that archives an asset pack.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetupdaterequest/data-data.dictionary"/>
public sealed class BackgroundAssetUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>backgroundAssets</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "backgroundAssets";

    /// <summary>
    /// The opaque resource ID of the asset pack to archive. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BackgroundAssetUpdateRequestDataAttributes Attributes { get; set; }
}
