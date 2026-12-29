using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Beta Crash Logs resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betacrashlog/attributes-data.dictionary"/>
public sealed class BetaCrashLogAttributes
{
    /// <summary>
    /// The text of the crash log. It describes a real person's device, so treat it as personal
    /// data.
    /// </summary>
    [JsonPropertyName("logText")]
    public string? LogText { get; set; }
}
