using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change the mapping of an Android app to an iOS app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/androidtoiosappmappingdetailupdaterequest"/>
public sealed class AndroidToIosAppMappingDetailUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AndroidToIosAppMappingDetailUpdateRequestData Data { get; set; }
}
