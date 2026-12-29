using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates an asset pack.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BackgroundAssetCreateRequestDataAttributes
{
    /// <summary>
    /// The ID of the asset pack, as it is in the manifest you packaged it with. The ID of an
    /// archived asset pack can't be used again. This attribute is required.
    /// </summary>
    [JsonPropertyName("assetPackIdentifier")]
    public required string AssetPackIdentifier { get; set; }
}
