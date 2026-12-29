using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change what a person on your team can see and do.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/userupdaterequest"/>
public sealed class UserUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required UserUpdateRequestData Data { get; set; }
}
