using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a Game Center detail.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterdetailcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterDetailCreateRequestDataRelationships
{
    /// <summary>
    /// The app to enable Game Center for, of type <c>apps</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("app")]
    public required RelationshipDeclaration App { get; set; }
}
