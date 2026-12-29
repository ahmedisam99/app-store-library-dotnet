using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Clip Domain Statuses resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipdomainstatus/attributes-data.dictionary"/>
public sealed class AppClipDomainStatusAttributes
{
    /// <summary>
    /// The domains that are associated with the App Clip, with the result for each.
    /// </summary>
    [JsonPropertyName("domains")]
    public AppClipDomainStatusAttributesDomains[]? Domains { get; set; }

    /// <summary>
    /// When App Store Connect last verified the domains.
    /// </summary>
    [JsonPropertyName("lastUpdatedDate")]
    public DateTimeOffset? LastUpdatedDate { get; set; }
}
