using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Whether an in-app event comes before the other events of the app on its product page.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appevent/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppEventPriority>))]
public enum AppEventPriority
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The event comes before the ones with a normal priority.
    /// </summary>
    [EnumMember(Value = "HIGH")]
    High,

    /// <summary>
    /// The event is in the order of the start times, the soonest first.
    /// </summary>
    [EnumMember(Value = "NORMAL")]
    Normal
}
