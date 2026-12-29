using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to map an Android app to an iOS app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/androidtoiosappmappingdetailcreaterequest"/>
public sealed class AndroidToIosAppMappingDetailCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AndroidToIosAppMappingDetailCreateRequestData Data { get; set; }
}
