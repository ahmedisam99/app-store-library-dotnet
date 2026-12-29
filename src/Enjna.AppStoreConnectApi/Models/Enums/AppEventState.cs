using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Where an in-app event sits on its way through App Review, onto the App Store and to its end.
/// </summary>
/// <remarks>
/// While an event is <see cref="WaitingForReview"/> or <see cref="InReview"/>, App Store Connect
/// Help says you can change only when and where it appears. Once it is <see cref="Approved"/>, you
/// can change its schedules and its priority. Once it is <see cref="Published"/>, you can change
/// only when it starts and ends, and after it starts, only when it ends.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appevent/attributes-data.dictionary"/>
/// <seealso href="https://developer.apple.com/help/app-store-connect/reference/in-app-events/in-app-event-statuses"/>
/// <seealso href="https://developer.apple.com/help/app-store-connect/offer-in-app-events/manage-events"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppEventState>))]
public enum AppEventState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// You are editing the event.
    /// </summary>
    [EnumMember(Value = "DRAFT")]
    Draft,

    /// <summary>
    /// The event is in a review submission that you haven't submitted yet.
    /// </summary>
    [EnumMember(Value = "READY_FOR_REVIEW")]
    ReadyForReview,

    /// <summary>
    /// You submitted the event, and App Review hasn't started on it.
    /// </summary>
    [EnumMember(Value = "WAITING_FOR_REVIEW")]
    WaitingForReview,

    /// <summary>
    /// App Review is reviewing the event.
    /// </summary>
    [EnumMember(Value = "IN_REVIEW")]
    InReview,

    /// <summary>
    /// App Review rejected the event. You can edit it and submit it again.
    /// </summary>
    [EnumMember(Value = "REJECTED")]
    Rejected,

    /// <summary>
    /// App Review accepted the event, but not everything submitted with it. Fix or remove the
    /// rejected items to move on.
    /// </summary>
    [EnumMember(Value = "ACCEPTED")]
    Accepted,

    /// <summary>
    /// App Review approved the event, and it appears on the App Store on its publish date.
    /// </summary>
    [EnumMember(Value = "APPROVED")]
    Approved,

    /// <summary>
    /// People can see the event on the App Store.
    /// </summary>
    [EnumMember(Value = "PUBLISHED")]
    Published,

    /// <summary>
    /// The event has ended.
    /// </summary>
    [EnumMember(Value = "PAST")]
    Past,

    /// <summary>
    /// You archived the event after it ended.
    /// </summary>
    [EnumMember(Value = "ARCHIVED")]
    Archived
}
