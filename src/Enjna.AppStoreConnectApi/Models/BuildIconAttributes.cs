using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Build Icons resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/buildicon/attributes-data.dictionary"/>
public sealed class BuildIconAttributes
{
    /// <summary>
    /// The icon itself, as a processed image asset.
    /// </summary>
    [JsonPropertyName("iconAsset")]
    public ImageAsset? IconAsset { get; set; }

    /// <summary>
    /// What the icon is for.
    /// </summary>
    [JsonPropertyName("iconType")]
    public IconAssetType? IconType { get; set; }

    /// <summary>
    /// Whether the icon has the Liquid Glass treatment applied.
    /// </summary>
    [JsonPropertyName("masked")]
    public bool? Masked { get; set; }

    /// <summary>
    /// The name of the icon.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }
}
