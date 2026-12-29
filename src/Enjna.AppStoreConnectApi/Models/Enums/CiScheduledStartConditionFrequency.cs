using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// How often a schedule starts a build.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cischeduledstartcondition/schedule-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CiScheduledStartConditionFrequency>))]
public enum CiScheduledStartConditionFrequency
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Every week.
    /// </summary>
    [EnumMember(Value = "WEEKLY")]
    Weekly,

    /// <summary>
    /// Every day.
    /// </summary>
    [EnumMember(Value = "DAILY")]
    Daily,

    /// <summary>
    /// Every hour.
    /// </summary>
    [EnumMember(Value = "HOURLY")]
    Hourly
}
