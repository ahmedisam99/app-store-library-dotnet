using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to add an alternative distribution key.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternativedistributionkeycreaterequest"/>
public sealed class AlternativeDistributionKeyCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AlternativeDistributionKeyCreateRequestData Data { get; set; }
}
