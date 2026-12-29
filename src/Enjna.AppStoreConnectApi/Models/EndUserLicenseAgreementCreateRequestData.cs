using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates an end user license agreement.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/enduserlicenseagreementcreaterequest/data-data.dictionary"/>
public sealed class EndUserLicenseAgreementCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>endUserLicenseAgreements</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "endUserLicenseAgreements";

    /// <summary>
    /// The attributes that describe the agreement to create. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required EndUserLicenseAgreementCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required EndUserLicenseAgreementCreateRequestDataRelationships Relationships { get; set; }
}
