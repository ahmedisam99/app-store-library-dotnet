using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes an end user license agreement.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/enduserlicenseagreementupdaterequest/data-data.dictionary"/>
public sealed class EndUserLicenseAgreementUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>endUserLicenseAgreements</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "endUserLicenseAgreements";

    /// <summary>
    /// The opaque resource ID of the end user license agreement to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public EndUserLicenseAgreementUpdateRequestDataAttributes? Attributes { get; set; }

    /// <summary>
    /// The relationships to change. Leave one unset to keep it as it is.
    /// </summary>
    [JsonPropertyName("relationships")]
    public EndUserLicenseAgreementUpdateRequestDataRelationships? Relationships { get; set; }
}
