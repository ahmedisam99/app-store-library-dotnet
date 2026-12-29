using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to create an in-app event.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appeventcreaterequest"/>
public sealed class AppEventCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppEventCreateRequestData Data { get; set; }
}
