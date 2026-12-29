using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to start a build.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cibuildruncreaterequest"/>
public sealed class CiBuildRunCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required CiBuildRunCreateRequestData Data { get; set; }
}
