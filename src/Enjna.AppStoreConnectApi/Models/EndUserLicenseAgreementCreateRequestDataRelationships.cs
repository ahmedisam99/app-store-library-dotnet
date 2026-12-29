using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates an end user license agreement.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/enduserlicenseagreementcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class EndUserLicenseAgreementCreateRequestDataRelationships
{
    /// <summary>
    /// The app the agreement is for, of type <c>apps</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("app")]
    public required RelationshipDeclaration App { get; set; }

    /// <summary>
    /// The territories the agreement applies in, of type <c>territories</c>. Apple's standard
    /// agreement applies in the rest. This relationship is required.
    /// </summary>
    [JsonPropertyName("territories")]
    public required RelationshipDeclarationList Territories { get; set; }
}
