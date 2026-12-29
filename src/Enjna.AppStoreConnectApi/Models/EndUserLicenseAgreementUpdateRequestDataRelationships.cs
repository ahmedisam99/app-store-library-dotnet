using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that changes an end user license agreement.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/enduserlicenseagreementupdaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class EndUserLicenseAgreementUpdateRequestDataRelationships
{
    /// <summary>
    /// The territories the agreement applies in, of type <c>territories</c>. They replace the ones
    /// it has, so name every one you want to keep.
    /// </summary>
    [JsonPropertyName("territories")]
    public RelationshipDeclarationList? Territories { get; set; }
}
