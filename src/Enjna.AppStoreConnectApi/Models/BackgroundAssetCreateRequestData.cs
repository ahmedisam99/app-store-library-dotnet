using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates an asset pack.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetcreaterequest/data-data.dictionary"/>
public sealed class BackgroundAssetCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>backgroundAssets</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "backgroundAssets";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BackgroundAssetCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required BackgroundAssetCreateRequestDataRelationships Relationships { get; set; }
}
