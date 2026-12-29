using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Encryption Declaration Documents resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appencryptiondeclarationdocument/attributes-data.dictionary"/>
public sealed class AppEncryptionDeclarationDocumentAttributes
{
    /// <summary>
    /// The size of the document, in bytes.
    /// </summary>
    [JsonPropertyName("fileSize")]
    public long? FileSize { get; set; }

    /// <summary>
    /// The name of the document, including its extension.
    /// </summary>
    [JsonPropertyName("fileName")]
    public string? FileName { get; set; }

    /// <summary>
    /// An opaque value that identifies the file to App Store Connect.
    /// </summary>
    [JsonPropertyName("assetToken")]
    public string? AssetToken { get; set; }

    /// <summary>
    /// The URL to download the document from.
    /// </summary>
    [JsonPropertyName("downloadUrl")]
    public string? DownloadUrl { get; set; }

    /// <summary>
    /// The MD5 checksum of the file you uploaded.
    /// </summary>
    [JsonPropertyName("sourceFileChecksum")]
    public string? SourceFileChecksum { get; set; }

    /// <summary>
    /// The parts to split the document into, and the request to send each one with. App Store
    /// Connect returns them when you reserve the document.
    /// </summary>
    [JsonPropertyName("uploadOperations")]
    public UploadOperation[]? UploadOperations { get; set; }

    /// <summary>
    /// How far the upload got, and anything App Store Connect flagged while it processed the file.
    /// </summary>
    [JsonPropertyName("assetDeliveryState")]
    public AppMediaAssetState? AssetDeliveryState { get; set; }
}
