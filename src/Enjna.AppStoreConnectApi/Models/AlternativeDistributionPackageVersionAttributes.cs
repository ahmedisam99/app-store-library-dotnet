using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an Alternative Distribution Package Versions resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternativedistributionpackageversion/attributes-data.dictionary"/>
public sealed class AlternativeDistributionPackageVersionAttributes
{
    /// <summary>
    /// The URL of a zip file with <c>manifest.json</c>, which lists the variants and deltas, and
    /// <c>signature</c>. Anyone who has the URL can use it until it expires, so don't log it.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>
    /// When <see cref="Url"/> stops working. Apple doesn't say how long one lasts. In its examples,
    /// each read of the resource returns a new one.
    /// </summary>
    [JsonPropertyName("urlExpirationDate")]
    public DateTimeOffset? UrlExpirationDate { get; set; }

    /// <summary>
    /// The number of this version of the package, such as <c>1</c>. It isn't the version of the
    /// app.
    /// </summary>
    [JsonPropertyName("version")]
    public string? Version { get; set; }

    /// <summary>
    /// The checksum of the zip file. Apple doesn't say how it is computed or written.
    /// </summary>
    [JsonPropertyName("fileChecksum")]
    public string? FileChecksum { get; set; }

    /// <summary>
    /// Whether this is the current version of the package.
    /// </summary>
    [JsonPropertyName("state")]
    public AlternativeDistributionPackageVersionState? State { get; set; }
}
