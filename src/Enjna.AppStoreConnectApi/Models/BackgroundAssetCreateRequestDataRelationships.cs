using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates an asset pack.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class BackgroundAssetCreateRequestDataRelationships
{
    /// <summary>
    /// The app that downloads the asset pack, of type <c>apps</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("app")]
    public required RelationshipDeclaration App { get; set; }
}
