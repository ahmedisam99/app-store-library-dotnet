using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to create a pass type ID.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/passtypeidcreaterequest"/>
public sealed class PassTypeIdCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required PassTypeIdCreateRequestData Data { get; set; }
}
