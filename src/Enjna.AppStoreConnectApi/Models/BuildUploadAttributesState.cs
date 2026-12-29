using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// How far the upload of a build got, and what App Store Connect has to say about it.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/buildupload/attributes-data.dictionary/state-data.dictionary"/>
public sealed class BuildUploadAttributesState
{
    /// <summary>
    /// How far the upload got.
    /// </summary>
    [JsonPropertyName("state")]
    public BuildUploadState? State { get; set; }

    /// <summary>
    /// The problems that made the upload fail. Solve all of them before you upload again.
    /// </summary>
    [JsonPropertyName("errors")]
    public StateDetail[]? Errors { get; set; }

    /// <summary>
    /// The problems App Store Connect accepted the build in spite of.
    /// </summary>
    [JsonPropertyName("warnings")]
    public StateDetail[]? Warnings { get; set; }

    /// <summary>
    /// Anything else App Store Connect has to say about the build.
    /// </summary>
    [JsonPropertyName("infos")]
    public StateDetail[]? Infos { get; set; }
}
