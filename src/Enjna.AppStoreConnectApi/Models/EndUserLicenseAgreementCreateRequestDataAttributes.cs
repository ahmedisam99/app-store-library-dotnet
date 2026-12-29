using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates an end user license agreement.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/enduserlicenseagreementcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class EndUserLicenseAgreementCreateRequestDataAttributes
{
    /// <summary>
    /// The text of the agreement, in plain text. App Store Connect strips HTML tags and keeps only
    /// line breaks. Put every language you want in this same text. This attribute is required.
    /// </summary>
    [JsonPropertyName("agreementText")]
    public required string AgreementText { get; set; }
}
