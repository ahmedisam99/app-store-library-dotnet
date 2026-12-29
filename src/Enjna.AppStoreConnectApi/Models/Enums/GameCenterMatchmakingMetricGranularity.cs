using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// How much time each data point of a matchmaking metric covers.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingapprequestsv1metricresponse/data-data.dictionary"/>
[JsonConverter(typeof(GameCenterMatchmakingMetricGranularityConverter))]
public enum GameCenterMatchmakingMetricGranularity
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// One day.
    /// </summary>
    [EnumMember(Value = "P1D")]
    OneDay,

    /// <summary>
    /// One hour.
    /// </summary>
    [EnumMember(Value = "PT1H")]
    OneHour,

    /// <summary>
    /// Fifteen minutes.
    /// </summary>
    [EnumMember(Value = "PT15M")]
    FifteenMinutes
}
