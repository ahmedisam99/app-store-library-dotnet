using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Beta License Agreements resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betalicenseagreement/attributes-data.dictionary"/>
public sealed class BetaLicenseAgreementAttributes
{
    /// <summary>
    /// The text of the agreement, which testers read in TestFlight.
    /// </summary>
    [JsonPropertyName("agreementText")]
    public string? AgreementText { get; set; }
}
