using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// A day on which a schedule starts a build.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cischeduledstartcondition/schedule-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CiScheduledStartConditionDay>))]
public enum CiScheduledStartConditionDay
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Sunday.
    /// </summary>
    [EnumMember(Value = "SUNDAY")]
    Sunday,

    /// <summary>
    /// Monday.
    /// </summary>
    [EnumMember(Value = "MONDAY")]
    Monday,

    /// <summary>
    /// Tuesday.
    /// </summary>
    [EnumMember(Value = "TUESDAY")]
    Tuesday,

    /// <summary>
    /// Wednesday.
    /// </summary>
    [EnumMember(Value = "WEDNESDAY")]
    Wednesday,

    /// <summary>
    /// Thursday.
    /// </summary>
    [EnumMember(Value = "THURSDAY")]
    Thursday,

    /// <summary>
    /// Friday.
    /// </summary>
    [EnumMember(Value = "FRIDAY")]
    Friday,

    /// <summary>
    /// Saturday.
    /// </summary>
    [EnumMember(Value = "SATURDAY")]
    Saturday
}
