using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to create a nomination.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/nominationcreaterequest"/>
public sealed class NominationCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required NominationCreateRequestData Data { get; set; }
}
