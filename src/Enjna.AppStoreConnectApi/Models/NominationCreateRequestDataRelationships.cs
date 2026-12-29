using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a nomination.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/nominationcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class NominationCreateRequestDataRelationships
{
    /// <summary>
    /// The apps the nomination is about, up to ten, of type <c>apps</c>. This relationship is
    /// required.
    /// </summary>
    [JsonPropertyName("relatedApps")]
    public required RelationshipDeclarationList RelatedApps { get; set; }

    /// <summary>
    /// The in-app events that belong to it, up to 25, of type <c>appEvents</c>.
    /// </summary>
    [JsonPropertyName("inAppEvents")]
    public RelationshipDeclarationList? InAppEvents { get; set; }

    /// <summary>
    /// The territories it is for, of type <c>territories</c>.
    /// </summary>
    [JsonPropertyName("supportedTerritories")]
    public RelationshipDeclarationList? SupportedTerritories { get; set; }
}
