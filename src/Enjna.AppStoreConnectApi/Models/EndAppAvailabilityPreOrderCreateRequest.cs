using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to end a pre-order early and release the app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/endappavailabilitypreordercreaterequest"/>
public sealed class EndAppAvailabilityPreOrderCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required EndAppAvailabilityPreOrderCreateRequestData Data { get; set; }
}
