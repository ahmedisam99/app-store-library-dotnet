using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a version of an asset pack.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetversioncreaterequest/data-data.dictionary"/>
public sealed class BackgroundAssetVersionCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>backgroundAssetVersions</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "backgroundAssetVersions";

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required BackgroundAssetVersionCreateRequestDataRelationships Relationships { get; set; }
}
