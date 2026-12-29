using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// How fast the monthly subscriptions of a sandbox tester renew. Shorter and longer subscriptions
/// follow the same speed, and so do billing retry and the grace period.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/sandboxtesterv2/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<SandboxTesterSubscriptionRenewalRate>))]
public enum SandboxTesterSubscriptionRenewalRate
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// A month takes an hour.
    /// </summary>
    [EnumMember(Value = "MONTHLY_RENEWAL_EVERY_ONE_HOUR")]
    MonthlyRenewalEveryOneHour,

    /// <summary>
    /// A month takes 30 minutes.
    /// </summary>
    [EnumMember(Value = "MONTHLY_RENEWAL_EVERY_THIRTY_MINUTES")]
    MonthlyRenewalEveryThirtyMinutes,

    /// <summary>
    /// A month takes 15 minutes.
    /// </summary>
    [EnumMember(Value = "MONTHLY_RENEWAL_EVERY_FIFTEEN_MINUTES")]
    MonthlyRenewalEveryFifteenMinutes,

    /// <summary>
    /// A month takes five minutes, which is the default.
    /// </summary>
    [EnumMember(Value = "MONTHLY_RENEWAL_EVERY_FIVE_MINUTES")]
    MonthlyRenewalEveryFiveMinutes,

    /// <summary>
    /// A month takes three minutes.
    /// </summary>
    [EnumMember(Value = "MONTHLY_RENEWAL_EVERY_THREE_MINUTES")]
    MonthlyRenewalEveryThreeMinutes
}
