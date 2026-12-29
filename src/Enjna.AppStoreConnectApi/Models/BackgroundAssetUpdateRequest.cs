using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to archive an asset pack.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetupdaterequest"/>
public sealed class BackgroundAssetUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required BackgroundAssetUpdateRequestData Data { get; set; }
}
