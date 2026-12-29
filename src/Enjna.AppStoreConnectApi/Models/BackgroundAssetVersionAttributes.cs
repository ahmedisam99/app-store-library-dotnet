using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Background Asset Versions resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetversion/attributes-data.dictionary"/>
public sealed class BackgroundAssetVersionAttributes
{
    /// <summary>
    /// The number of the version, such as <c>1</c>. App Store Connect assigns it.
    /// </summary>
    [JsonPropertyName("version")]
    public string? Version { get; set; }

    /// <summary>
    /// How far the upload of the version got. Its releases say where people can get it.
    /// </summary>
    [JsonPropertyName("state")]
    public BackgroundAssetVersionState? State { get; set; }

    /// <summary>
    /// What App Store Connect has to say about the state, such as why the version failed.
    /// </summary>
    [JsonPropertyName("stateDetails")]
    public BackgroundAssetVersionAttributesStateDetails? StateDetails { get; set; }

    /// <summary>
    /// The platforms that can download the version, from its manifest.
    /// </summary>
    [JsonPropertyName("platforms")]
    public Platform[]? Platforms { get; set; }

    /// <summary>
    /// The language of the version, from its manifest, such as <c>en-US</c>. An asset pack that
    /// isn't localized has none.
    /// </summary>
    [JsonPropertyName("locale")]
    public string? Locale { get; set; }

    /// <summary>
    /// When the version was created.
    /// </summary>
    [JsonPropertyName("createdDate")]
    public DateTimeOffset? CreatedDate { get; set; }
}
