using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// What App Store Connect has to say about the state of an asset pack version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetversion/attributes-data.dictionary/statedetails-data.dictionary"/>
public sealed class BackgroundAssetVersionAttributesStateDetails
{
    /// <summary>
    /// The problems that made the version fail.
    /// </summary>
    [JsonPropertyName("errors")]
    public StateDetail[]? Errors { get; set; }

    /// <summary>
    /// The problems App Store Connect accepted the version in spite of.
    /// </summary>
    [JsonPropertyName("warnings")]
    public StateDetail[]? Warnings { get; set; }

    /// <summary>
    /// Anything else App Store Connect has to say about the version.
    /// </summary>
    [JsonPropertyName("infos")]
    public StateDetail[]? Infos { get; set; }
}
