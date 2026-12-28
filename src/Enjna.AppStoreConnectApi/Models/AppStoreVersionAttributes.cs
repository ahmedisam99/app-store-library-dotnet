using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Store Versions resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversion/attributes-data.dictionary"/>
public sealed class AppStoreVersionAttributes
{
    /// <summary>
    /// The platform the version is for.
    /// </summary>
    [JsonPropertyName("platform")]
    public Platform? Platform { get; set; }

    /// <summary>
    /// The version number people see, such as <c>1.0.2</c>.
    /// </summary>
    [JsonPropertyName("versionString")]
    public string? VersionString { get; set; }

    /// <summary>
    /// Where the version sits on its way through App Review and onto the App Store.
    /// </summary>
    [JsonPropertyName("appVersionState")]
    public AppVersionState? AppVersionState { get; set; }

    /// <summary>
    /// The copyright notice of the version.
    /// </summary>
    [JsonPropertyName("copyright")]
    public string? Copyright { get; set; }

    /// <summary>
    /// The kind of review the version goes through.
    /// </summary>
    [JsonPropertyName("reviewType")]
    public AppStoreVersionReviewType? ReviewType { get; set; }

    /// <summary>
    /// How the version goes live once it is approved.
    /// </summary>
    [JsonPropertyName("releaseType")]
    public AppStoreVersionReleaseType? ReleaseType { get; set; }

    /// <summary>
    /// The earliest time a scheduled version goes live.
    /// </summary>
    [JsonPropertyName("earliestReleaseDate")]
    public DateTimeOffset? EarliestReleaseDate { get; set; }

    /// <summary>
    /// Whether people can download the version.
    /// </summary>
    [JsonPropertyName("downloadable")]
    public bool? Downloadable { get; set; }

    /// <summary>
    /// When you created the version.
    /// </summary>
    [JsonPropertyName("createdDate")]
    public DateTimeOffset? CreatedDate { get; set; }
}
