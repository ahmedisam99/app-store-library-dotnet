using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change the license agreement for the testers of an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betalicenseagreementupdaterequest"/>
public sealed class BetaLicenseAgreementUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required BetaLicenseAgreementUpdateRequestData Data { get; set; }
}
