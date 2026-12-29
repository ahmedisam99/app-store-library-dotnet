using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Background Assets resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundasset/attributes-data.dictionary"/>
public sealed class BackgroundAssetAttributes
{
    /// <summary>
    /// The ID of the asset pack, which is the one your app's code uses.
    /// </summary>
    [JsonPropertyName("assetPackIdentifier")]
    public string? AssetPackIdentifier { get; set; }

    /// <summary>
    /// Whether the asset pack is archived, which is for good.
    /// </summary>
    [JsonPropertyName("archived")]
    public bool? Archived { get; set; }

    /// <summary>
    /// When the asset pack was created.
    /// </summary>
    [JsonPropertyName("createdDate")]
    public DateTimeOffset? CreatedDate { get; set; }

    /// <summary>
    /// How many bytes the asset pack occupies.
    /// </summary>
    [JsonPropertyName("usedBytes")]
    public long? UsedBytes { get; set; }
}
