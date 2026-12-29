using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to add a language to app information.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appinfolocalizationcreaterequest"/>
public sealed class AppInfoLocalizationCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppInfoLocalizationCreateRequestData Data { get; set; }
}
