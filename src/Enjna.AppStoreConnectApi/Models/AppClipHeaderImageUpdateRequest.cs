using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to commit the header image of a default App Clip experience once you
/// finish uploading the file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipheaderimageupdaterequest"/>
public sealed class AppClipHeaderImageUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppClipHeaderImageUpdateRequestData Data { get; set; }
}
