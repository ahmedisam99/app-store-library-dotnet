using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change app information in one language.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appinfolocalizationupdaterequest"/>
public sealed class AppInfoLocalizationUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppInfoLocalizationUpdateRequestData Data { get; set; }
}
