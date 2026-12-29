using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Routing App Coverages resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/routingappcoverage/attributes-data.dictionary"/>
public sealed class RoutingAppCoverageAttributes
{
    /// <summary>
    /// The size of the coverage file, in bytes.
    /// </summary>
    [JsonPropertyName("fileSize")]
    public long? FileSize { get; set; }

    /// <summary>
    /// The name of the coverage file, including its extension.
    /// </summary>
    [JsonPropertyName("fileName")]
    public string? FileName { get; set; }

    /// <summary>
    /// The MD5 checksum of the file you uploaded.
    /// </summary>
    [JsonPropertyName("sourceFileChecksum")]
    public string? SourceFileChecksum { get; set; }

    /// <summary>
    /// The parts to split the coverage file into, and the request to send each one with. App Store
    /// Connect returns them when you reserve the coverage file.
    /// </summary>
    [JsonPropertyName("uploadOperations")]
    public UploadOperation[]? UploadOperations { get; set; }

    /// <summary>
    /// How far the upload got, and anything App Store Connect flagged while it processed the file.
    /// </summary>
    [JsonPropertyName("assetDeliveryState")]
    public AppMediaAssetState? AssetDeliveryState { get; set; }
}
