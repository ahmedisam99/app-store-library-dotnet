using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change an end user license agreement.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/enduserlicenseagreementupdaterequest"/>
public sealed class EndUserLicenseAgreementUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required EndUserLicenseAgreementUpdateRequestData Data { get; set; }
}
