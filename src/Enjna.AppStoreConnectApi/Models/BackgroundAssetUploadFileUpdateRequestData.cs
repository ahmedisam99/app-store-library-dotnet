using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that commits a file of an asset pack version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetuploadfileupdaterequest/data-data.dictionary"/>
public sealed class BackgroundAssetUploadFileUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>backgroundAssetUploadFiles</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "backgroundAssetUploadFiles";

    /// <summary>
    /// The opaque resource ID of the file to commit. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BackgroundAssetUploadFileUpdateRequestDataAttributes Attributes { get; set; }
}
