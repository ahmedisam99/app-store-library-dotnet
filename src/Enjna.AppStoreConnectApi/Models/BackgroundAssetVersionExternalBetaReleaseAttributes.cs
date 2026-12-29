using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Background Asset Version External Beta Releases resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetversionexternalbetarelease/attributes-data.dictionary"/>
public sealed class BackgroundAssetVersionExternalBetaReleaseAttributes
{
    /// <summary>
    /// Where the version is on its way to testers outside your team.
    /// </summary>
    [JsonPropertyName("state")]
    public BackgroundAssetVersionExternalBetaReleaseState? State { get; set; }
}
