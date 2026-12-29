using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that activates an Apple Pay Payment Processing certificate.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/certificateupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class CertificateUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// Set this to <c>true</c> to use this certificate for payments. The one in use until now is
    /// then no longer activated. Apple doesn't describe <c>false</c>. This attribute is required.
    /// </summary>
    [JsonPropertyName("activated")]
    public required bool Activated { get => Get<bool>(); set => Set(value); }
}
