using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that reserves a file of an asset pack version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetuploadfilecreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BackgroundAssetUploadFileCreateRequestDataAttributes
{
    /// <summary>
    /// What the file is. The asset pack itself is
    /// <see cref="BackgroundAssetUploadFileAssetType.Asset"/>. This attribute is required.
    /// </summary>
    [JsonPropertyName("assetType")]
    public required BackgroundAssetUploadFileAssetType AssetType { get; set; }

    /// <summary>
    /// The name of the file, including its extension. This attribute is required.
    /// </summary>
    [JsonPropertyName("fileName")]
    public required string FileName { get; set; }

    /// <summary>
    /// The size of the whole file, in bytes. This attribute is required.
    /// </summary>
    [JsonPropertyName("fileSize")]
    public required long FileSize { get; set; }
}
