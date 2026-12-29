using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes an App Store version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppStoreVersionUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The version number people see, such as <c>1.0.2</c>.
    /// </summary>
    [JsonPropertyName("versionString")]
    public string? VersionString { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The year and the owner of the rights to the app, such as <c>2026 Example, Inc.</c> The App
    /// Store adds the copyright symbol. A version needs this before you can submit it.
    /// </summary>
    [JsonPropertyName("copyright")]
    public string? Copyright { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The kind of review the version goes through. A version that is eligible for both starts out
    /// as both.
    /// </summary>
    [JsonPropertyName("reviewType")]
    public AppStoreVersionReviewType? ReviewType { get => Get<AppStoreVersionReviewType?>(); set => Set(value); }

    /// <summary>
    /// How the version goes live once it is approved.
    /// </summary>
    /// <remarks>
    /// The first release of an app that is set up for pre-order has to be
    /// <see cref="AppStoreVersionReleaseType.Manual"/>.
    /// </remarks>
    [JsonPropertyName("releaseType")]
    public AppStoreVersionReleaseType? ReleaseType { get => Get<AppStoreVersionReleaseType?>(); set => Set(value); }

    /// <summary>
    /// The earliest time the version goes live, for a release type of
    /// <see cref="AppStoreVersionReleaseType.Scheduled"/>.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("earliestReleaseDate")]
    public DateTimeOffset? EarliestReleaseDate { get => Get<DateTimeOffset?>(); set => Set(value); }

    /// <summary>
    /// Whether people can download the version. Set it to <c>false</c> to take an earlier version
    /// with a legal or usability issue off the App Store.
    /// </summary>
    [JsonPropertyName("downloadable")]
    public bool? Downloadable { get => Get<bool?>(); set => Set(value); }
}
