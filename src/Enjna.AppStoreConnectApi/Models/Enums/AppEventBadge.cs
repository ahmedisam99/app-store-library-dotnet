using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// The kind of an in-app event, which the App Store shows above its name.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appevent/attributes-data.dictionary"/>
/// <seealso href="https://developer.apple.com/help/app-store-connect/reference/in-app-events/in-app-event-badges"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppEventBadge>))]
public enum AppEventBadge
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Something that everyone experiences at the same time, such as a match or a concert.
    /// </summary>
    [EnumMember(Value = "LIVE_EVENT")]
    LiveEvent,

    /// <summary>
    /// Content that is available for the first time, such as a movie.
    /// </summary>
    [EnumMember(Value = "PREMIERE")]
    Premiere,

    /// <summary>
    /// A goal to reach before the event ends.
    /// </summary>
    [EnumMember(Value = "CHALLENGE")]
    Challenge,

    /// <summary>
    /// A contest in which people compete for a ranking or a prize.
    /// </summary>
    [EnumMember(Value = "COMPETITION")]
    Competition,

    /// <summary>
    /// New content, storylines or media, such as the next season of a show.
    /// </summary>
    [EnumMember(Value = "NEW_SEASON")]
    NewSeason,

    /// <summary>
    /// Significant new features or content, beyond minor improvements and fixes.
    /// </summary>
    [EnumMember(Value = "MAJOR_UPDATE")]
    MajorUpdate,

    /// <summary>
    /// A limited-time event that no other badge fits, such as a collaboration.
    /// </summary>
    [EnumMember(Value = "SPECIAL_EVENT")]
    SpecialEvent
}
