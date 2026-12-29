using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Build Upload Files resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/builduploadfile/attributes-data.dictionary"/>
public sealed class BuildUploadFileAttributes
{
    /// <summary>
    /// What the file is. The build itself is <see cref="BuildUploadFileAssetType.Asset"/>.
    /// </summary>
    [JsonPropertyName("assetType")]
    public BuildUploadFileAssetType? AssetType { get; set; }

    /// <summary>
    /// The name of the file, including its extension.
    /// </summary>
    [JsonPropertyName("fileName")]
    public string? FileName { get; set; }

    /// <summary>
    /// The size of the file, in bytes.
    /// </summary>
    [JsonPropertyName("fileSize")]
    public long? FileSize { get; set; }

    /// <summary>
    /// The format of the file.
    /// </summary>
    [JsonPropertyName("uti")]
    public BuildUploadFileUti? Uti { get; set; }

    /// <summary>
    /// The token that identifies the file at App Store Connect.
    /// </summary>
    [JsonPropertyName("assetToken")]
    public string? AssetToken { get; set; }

    /// <summary>
    /// Whether the file arrived. The state of the build upload says whether App Store Connect
    /// accepted the build.
    /// </summary>
    [JsonPropertyName("assetDeliveryState")]
    public AppMediaAssetState? AssetDeliveryState { get; set; }

    /// <summary>
    /// The checksums you committed the file with.
    /// </summary>
    [JsonPropertyName("sourceFileChecksums")]
    public Checksums? SourceFileChecksums { get; set; }

    /// <summary>
    /// The parts to split the file into, and the request to send each one with. Pass them to
    /// <see cref="AppStoreConnectAPIClient.UploadFileAsync"/>.
    /// </summary>
    [JsonPropertyName("uploadOperations")]
    public DeliveryFileUploadOperation[]? UploadOperations { get; set; }
}
