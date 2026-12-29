using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Background Asset Version App Store Releases resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetversionappstorerelease/attributes-data.dictionary"/>
public sealed class BackgroundAssetVersionAppStoreReleaseAttributes
{
    /// <summary>
    /// Where the version is on its way to people on the App Store.
    /// </summary>
    [JsonPropertyName("state")]
    public BackgroundAssetVersionAppStoreReleaseState? State { get; set; }
}
