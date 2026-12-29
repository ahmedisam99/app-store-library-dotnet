using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes an App Store version phased release.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionphasedreleaseupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppStoreVersionPhasedReleaseUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The state to move the phased release to: <see cref="PhasedReleaseState.Paused"/> to pause
    /// it, <see cref="PhasedReleaseState.Active"/> to resume it, or
    /// <see cref="PhasedReleaseState.Complete"/> to release the version to everyone with automatic
    /// updates.
    /// </summary>
    [JsonPropertyName("phasedReleaseState")]
    public PhasedReleaseState? PhasedReleaseState { get => Get<PhasedReleaseState?>(); set => Set(value); }
}
