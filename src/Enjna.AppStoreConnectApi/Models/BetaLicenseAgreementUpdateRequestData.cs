using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a beta license agreement.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betalicenseagreementupdaterequest/data-data.dictionary"/>
public sealed class BetaLicenseAgreementUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>betaLicenseAgreements</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "betaLicenseAgreements";

    /// <summary>
    /// The opaque resource ID of the license agreement to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BetaLicenseAgreementUpdateRequestDataAttributes Attributes { get; set; }
}
