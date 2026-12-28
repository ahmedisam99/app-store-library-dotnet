using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// The categories of power and performance metrics Apple reports for an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/metriccategory"/>
[JsonConverter(typeof(JsonEnumMemberConverter<MetricCategory>))]
public enum MetricCategory
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The number of seconds per hour that the main thread of the app is unresponsive for more than
    /// 250 ms.
    /// </summary>
    [EnumMember(Value = "HANG")]
    Hang,

    /// <summary>
    /// The average time, in milliseconds, between a person tapping the app icon and the system
    /// drawing a screen other than the launch screen.
    /// </summary>
    [EnumMember(Value = "LAUNCH")]
    Launch,

    /// <summary>
    /// The amount of memory the app uses, in megabytes.
    /// </summary>
    [EnumMember(Value = "MEMORY")]
    Memory,

    /// <summary>
    /// The number of megabytes per day the app writes to long-term storage.
    /// </summary>
    [EnumMember(Value = "DISK")]
    Disk,

    /// <summary>
    /// The amount of battery power the app uses over a 24-hour period while the device is
    /// disconnected from power.
    /// </summary>
    [EnumMember(Value = "BATTERY")]
    Battery,

    /// <summary>
    /// The average number of times per day the app terminates without a person asking it to,
    /// including in the background.
    /// </summary>
    [EnumMember(Value = "TERMINATION")]
    Termination,

    /// <summary>
    /// The hitch rate of the app, which tracks interruptions across scrolling, transitions, and
    /// other continuous motion.
    /// </summary>
    [EnumMember(Value = "ANIMATION")]
    Animation,

    /// <summary>
    /// The data usage and binary size of the app.
    /// </summary>
    [EnumMember(Value = "STORAGE")]
    Storage
}
