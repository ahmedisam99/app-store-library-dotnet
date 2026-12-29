using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates an App Store version phased release.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionphasedreleasecreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppStoreVersionPhasedReleaseCreateRequestDataAttributes
{
    /// <summary>
    /// The state the phased release starts in. Apple doesn't say which it takes here, or what it
    /// uses when you leave this out.
    /// </summary>
    [JsonPropertyName("phasedReleaseState")]
    public PhasedReleaseState? PhasedReleaseState { get; set; }
}
