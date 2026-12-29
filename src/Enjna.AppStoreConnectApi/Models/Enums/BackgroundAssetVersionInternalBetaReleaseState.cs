using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Where an asset pack version is on its way to testers in your team.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetversioninternalbetarelease/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<BackgroundAssetVersionInternalBetaReleaseState>))]
public enum BackgroundAssetVersionInternalBetaReleaseState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// TestFlight uses this version for internal testing.
    /// </summary>
    [EnumMember(Value = "READY_FOR_TESTING")]
    ReadyForTesting,

    /// <summary>
    /// A newer version took its place.
    /// </summary>
    [EnumMember(Value = "SUPERSEDED")]
    Superseded
}
