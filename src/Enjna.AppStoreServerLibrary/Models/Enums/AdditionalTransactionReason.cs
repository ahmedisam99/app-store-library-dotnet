using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models.Enums;

/// <summary>
/// The reason that more than one transaction represents a subscription period.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/additionaltransactionreason"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AdditionalTransactionReason>))]
public enum AdditionalTransactionReason
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The group purchaser added seats to the subscription during the period.
    /// </summary>
    [EnumMember(Value = "SEAT_ADDITION")]
    SeatAddition
}
