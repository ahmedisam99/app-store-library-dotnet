using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// How a proposed subscription price compares with the current one.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscriptionpricechangepreview/attributes-data.dictionary/changeresults-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<SubscriptionPriceChangeType>))]
public enum SubscriptionPriceChangeType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The proposed price is higher for one or more seats and lower for none, so existing
    /// subscribers can keep their current price.
    /// </summary>
    [EnumMember(Value = "INCREASE_PRESERVABLE")]
    IncreasePreservable,

    /// <summary>
    /// The proposed price is a decrease, so existing subscribers can't keep their current price.
    /// </summary>
    [EnumMember(Value = "DECREASE_NOT_PRESERVABLE")]
    DecreaseNotPreservable,

    /// <summary>
    /// The proposed price is higher for some seats and lower for others, so existing subscribers
    /// can't keep their current price.
    /// </summary>
    [EnumMember(Value = "MIXED_NOT_PRESERVABLE")]
    MixedNotPreservable,

    /// <summary>
    /// The proposed price doesn't change what existing subscribers pay.
    /// </summary>
    [EnumMember(Value = "NO_CHANGE")]
    NoChange
}
