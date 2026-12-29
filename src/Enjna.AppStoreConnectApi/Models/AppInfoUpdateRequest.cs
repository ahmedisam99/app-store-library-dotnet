using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change the App Store categories of an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appinfoupdaterequest"/>
public sealed class AppInfoUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppInfoUpdateRequestData Data { get; set; }
}
