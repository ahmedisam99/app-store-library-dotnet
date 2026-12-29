using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change what people read about an in-app event in one language.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appeventlocalizationupdaterequest"/>
public sealed class AppEventLocalizationUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppEventLocalizationUpdateRequestData Data { get; set; }
}
