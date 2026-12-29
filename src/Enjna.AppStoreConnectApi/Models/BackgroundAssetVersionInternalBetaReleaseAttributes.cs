using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Background Asset Version Internal Beta Releases resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetversioninternalbetarelease/attributes-data.dictionary"/>
public sealed class BackgroundAssetVersionInternalBetaReleaseAttributes
{
    /// <summary>
    /// Where the version is on its way to testers in your team.
    /// </summary>
    [JsonPropertyName("state")]
    public BackgroundAssetVersionInternalBetaReleaseState? State { get; set; }
}
