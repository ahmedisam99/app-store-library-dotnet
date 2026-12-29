using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a beta license agreement.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betalicenseagreementupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BetaLicenseAgreementUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The text of the agreement, which testers read in TestFlight.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("agreementText")]
    public string? AgreementText { get => Get<string?>(); set => Set(value); }
}
