using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// A market that offers a subscription for purchase in quantities greater than one.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscription/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<SubscriptionMarket>))]
public enum SubscriptionMarket
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The App Store.
    /// </summary>
    [EnumMember(Value = "APP_STORE")]
    AppStore,

    /// <summary>
    /// Apple Business Manager, for enterprise organizations.
    /// </summary>
    [EnumMember(Value = "APPLE_BUSINESS")]
    AppleBusiness,

    /// <summary>
    /// Apple School Manager, for education institutions.
    /// </summary>
    [EnumMember(Value = "APPLE_SCHOOL")]
    AppleSchool
}
