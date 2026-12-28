using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models.Enums;

/// <summary>
/// The kind of multiseat purchase a customer's access comes from.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/grouptype"/>
[JsonConverter(typeof(JsonEnumMemberConverter<GroupType>))]
public enum GroupType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// An organization bought seats through Volume Purchasing and assigned one to the customer.
    /// </summary>
    [EnumMember(Value = "ORGANIZATION")]
    Organization,

    /// <summary>
    /// A subscriber bought seats through Group Purchases and invited the customer to join.
    /// </summary>
    [EnumMember(Value = "CONSUMER")]
    Consumer
}
