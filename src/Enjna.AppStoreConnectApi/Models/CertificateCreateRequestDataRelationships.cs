using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a certificate.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/certificatecreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class CertificateCreateRequestDataRelationships
{
    /// <summary>
    /// The merchant ID that an Apple Pay certificate belongs to, of type <c>merchantIds</c>.
    /// </summary>
    [JsonPropertyName("merchantId")]
    public RelationshipDeclaration? MerchantId { get; set; }

    /// <summary>
    /// The pass type ID that a Pass Type ID certificate belongs to, of type <c>passTypeIds</c>.
    /// </summary>
    [JsonPropertyName("passTypeId")]
    public RelationshipDeclaration? PassTypeId { get; set; }
}
