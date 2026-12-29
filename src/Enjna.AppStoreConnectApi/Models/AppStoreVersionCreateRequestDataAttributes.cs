using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates an App Store version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversioncreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppStoreVersionCreateRequestDataAttributes
{
    /// <summary>
    /// The platform the version is for. This attribute is required.
    /// </summary>
    [JsonPropertyName("platform")]
    public required Platform Platform { get; set; }

    /// <summary>
    /// The version number people see, such as <c>1.0.2</c>. This attribute is required.
    /// </summary>
    [JsonPropertyName("versionString")]
    public required string VersionString { get; set; }

    /// <summary>
    /// The year and the owner of the rights to the app, such as <c>2026 Example, Inc.</c> The App
    /// Store adds the copyright symbol. A version needs this before you can submit it.
    /// </summary>
    [JsonPropertyName("copyright")]
    public string? Copyright { get; set; }

    /// <summary>
    /// The kind of review the version goes through. A version that is eligible for both starts out
    /// as both.
    /// </summary>
    [JsonPropertyName("reviewType")]
    public AppStoreVersionReviewType? ReviewType { get; set; }

    /// <summary>
    /// How the version goes live once it is approved.
    /// </summary>
    /// <remarks>
    /// The first release of an app that is set up for pre-order has to be
    /// <see cref="AppStoreVersionReleaseType.Manual"/>.
    /// </remarks>
    [JsonPropertyName("releaseType")]
    public AppStoreVersionReleaseType? ReleaseType { get; set; }

    /// <summary>
    /// The earliest time the version goes live, for a release type of
    /// <see cref="AppStoreVersionReleaseType.Scheduled"/>.
    /// </summary>
    [JsonPropertyName("earliestReleaseDate")]
    public DateTimeOffset? EarliestReleaseDate { get; set; }
}
