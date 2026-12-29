using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates an App Store version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversioncreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppStoreVersionCreateRequestDataRelationships
{
    /// <summary>
    /// The app the version belongs to, of type <c>apps</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("app")]
    public required RelationshipDeclaration App { get; set; }

    /// <summary>
    /// The localizations of the version, of type <c>appStoreVersionLocalizations</c>.
    /// </summary>
    [JsonPropertyName("appStoreVersionLocalizations")]
    public RelationshipDeclarationList? AppStoreVersionLocalizations { get; set; }

    /// <summary>
    /// The build to attach to the version, of type <c>builds</c>. You can also attach it later.
    /// </summary>
    [JsonPropertyName("build")]
    public RelationshipDeclaration? Build { get; set; }
}
