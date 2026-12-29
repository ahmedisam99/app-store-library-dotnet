using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes an end user license agreement.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/enduserlicenseagreementupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class EndUserLicenseAgreementUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The text of the agreement, in plain text. App Store Connect strips HTML tags and keeps only
    /// line breaks. Put every language you want in this same text.
    /// </summary>
    [JsonPropertyName("agreementText")]
    public string? AgreementText { get => Get<string?>(); set => Set(value); }
}
