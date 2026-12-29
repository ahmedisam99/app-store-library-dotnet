using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an End User License Agreements resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/enduserlicenseagreement/attributes-data.dictionary"/>
public sealed class EndUserLicenseAgreementAttributes
{
    /// <summary>
    /// The text of the agreement.
    /// </summary>
    [JsonPropertyName("agreementText")]
    public string? AgreementText { get; set; }
}
