using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to reserve the header image of a default App Clip experience before you
/// upload the file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipheaderimagecreaterequest"/>
public sealed class AppClipHeaderImageCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppClipHeaderImageCreateRequestData Data { get; set; }
}
