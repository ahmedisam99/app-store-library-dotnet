using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The code behind the worst performance problems of an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/xcodeoverview/signatures-data.dictionary"/>
public sealed class XcodeOverviewSignatures
{
    /// <summary>
    /// The code responsible for the most hangs.
    /// </summary>
    [JsonPropertyName("topHangPoint")]
    public PerformanceSignature[]? TopHangPoint { get; set; }

    /// <summary>
    /// The code responsible for the longest launch times.
    /// </summary>
    [JsonPropertyName("topLaunchPoint")]
    public PerformanceSignature[]? TopLaunchPoint { get; set; }

    /// <summary>
    /// The code responsible for the most disk writes.
    /// </summary>
    [JsonPropertyName("topDiskWritePoint")]
    public PerformanceSignature[]? TopDiskWritePoint { get; set; }
}
