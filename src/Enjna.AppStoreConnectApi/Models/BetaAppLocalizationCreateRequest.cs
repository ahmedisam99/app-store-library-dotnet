using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to add a language to what testers read about an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaapplocalizationcreaterequest"/>
public sealed class BetaAppLocalizationCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required BetaAppLocalizationCreateRequestData Data { get; set; }
}
