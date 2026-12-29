using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that reserves a routing app coverage.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/routingappcoveragecreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class RoutingAppCoverageCreateRequestDataAttributes
{
    /// <summary>
    /// The size of the coverage file, in bytes. App Store Connect uses it to decide how to split
    /// the upload. This attribute is required.
    /// </summary>
    [JsonPropertyName("fileSize")]
    public required long FileSize { get; set; }

    /// <summary>
    /// The name of the coverage file you are about to upload, including its extension. This
    /// attribute is required.
    /// </summary>
    [JsonPropertyName("fileName")]
    public required string FileName { get; set; }
}
