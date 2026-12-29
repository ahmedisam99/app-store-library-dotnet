using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// Whether Apple could verify one domain that opens an App Clip.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipdomainstatus/attributes-data.dictionary/domains-data.dictionary"/>
public sealed class AppClipDomainStatusAttributesDomains
{
    /// <summary>
    /// The domain.
    /// </summary>
    [JsonPropertyName("domain")]
    public string? Domain { get; set; }

    /// <summary>
    /// Whether the domain and the App Clip name each other correctly. If not, people can't open the
    /// App Clip through links on it.
    /// </summary>
    [JsonPropertyName("isValid")]
    public bool? IsValid { get; set; }

    /// <summary>
    /// When App Store Connect last verified the domain.
    /// </summary>
    [JsonPropertyName("lastUpdatedDate")]
    public DateTimeOffset? LastUpdatedDate { get; set; }

    /// <summary>
    /// What is wrong with the domain.
    /// </summary>
    [JsonPropertyName("errorCode")]
    public AppClipDomainStatusErrorCode? ErrorCode { get; set; }
}
