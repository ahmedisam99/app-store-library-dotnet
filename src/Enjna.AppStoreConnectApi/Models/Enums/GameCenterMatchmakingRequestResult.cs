using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// How a match request ended.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingapprequestsv1metricresponse/data-data.dictionary/dimensions-data.dictionary/result-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<GameCenterMatchmakingRequestResult>))]
public enum GameCenterMatchmakingRequestResult
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Game Center found a match.
    /// </summary>
    [EnumMember(Value = "MATCHED")]
    Matched,

    /// <summary>
    /// The request was canceled.
    /// </summary>
    [EnumMember(Value = "CANCELED")]
    Canceled,

    /// <summary>
    /// The request expired without a match.
    /// </summary>
    [EnumMember(Value = "EXPIRED")]
    Expired
}
