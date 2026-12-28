using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Whether customers can buy a subscription in quantities greater than one.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscription/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<SubscriptionMultiSeatStatus>))]
public enum SubscriptionMultiSeatStatus
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Customers can buy several seats. This is the default.
    /// </summary>
    [EnumMember(Value = "ENABLED")]
    Enabled,

    /// <summary>
    /// Customers can buy one seat only. Existing multiseat subscriptions keep renewing with the
    /// seats they have.
    /// </summary>
    [EnumMember(Value = "DISABLED")]
    Disabled
}
