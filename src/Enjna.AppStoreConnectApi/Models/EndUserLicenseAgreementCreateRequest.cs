using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to give an app a license agreement of your own.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/enduserlicenseagreementcreaterequest"/>
public sealed class EndUserLicenseAgreementCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required EndUserLicenseAgreementCreateRequestData Data { get; set; }
}
