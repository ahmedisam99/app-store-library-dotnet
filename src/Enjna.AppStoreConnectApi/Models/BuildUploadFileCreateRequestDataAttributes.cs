using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that reserves a file of a build upload.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/builduploadfilecreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BuildUploadFileCreateRequestDataAttributes
{
    /// <summary>
    /// What the file is. The build itself is <see cref="BuildUploadFileAssetType.Asset"/>. This
    /// attribute is required.
    /// </summary>
    [JsonPropertyName("assetType")]
    public required BuildUploadFileAssetType AssetType { get; set; }

    /// <summary>
    /// The name of the file, including its extension. This attribute is required.
    /// </summary>
    [JsonPropertyName("fileName")]
    public required string FileName { get; set; }

    /// <summary>
    /// The size of the whole file, in bytes. The commit fails if App Store Connect receives another
    /// number of bytes. This attribute is required.
    /// </summary>
    [JsonPropertyName("fileSize")]
    public required long FileSize { get; set; }

    /// <summary>
    /// The format of the file. This attribute is required.
    /// </summary>
    [JsonPropertyName("uti")]
    public required BuildUploadFileUti Uti { get; set; }
}
