using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a version of an asset pack.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetversioncreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class BackgroundAssetVersionCreateRequestDataRelationships
{
    /// <summary>
    /// The asset pack to create a version of, of type <c>backgroundAssets</c>. This relationship is
    /// required.
    /// </summary>
    [JsonPropertyName("backgroundAsset")]
    public required RelationshipDeclaration BackgroundAsset { get; set; }
}
