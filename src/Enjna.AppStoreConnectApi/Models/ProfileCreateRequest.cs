using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to create a provisioning profile.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/profilecreaterequest"/>
public sealed class ProfileCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required ProfileCreateRequestData Data { get; set; }
}
