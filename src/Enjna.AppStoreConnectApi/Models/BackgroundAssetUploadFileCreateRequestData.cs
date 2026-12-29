using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that reserves a file of an asset pack version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetuploadfilecreaterequest/data-data.dictionary"/>
public sealed class BackgroundAssetUploadFileCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>backgroundAssetUploadFiles</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "backgroundAssetUploadFiles";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BackgroundAssetUploadFileCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required BackgroundAssetUploadFileCreateRequestDataRelationships Relationships { get; set; }
}
