using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to add a language to an in-app event.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appeventlocalizationcreaterequest"/>
public sealed class AppEventLocalizationCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppEventLocalizationCreateRequestData Data { get; set; }
}
