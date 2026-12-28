using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models.Enums;

/// <summary>
/// The store the customer obtained the app from.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/storetype"/>
[JsonConverter(typeof(JsonEnumMemberConverter<StoreType>))]
public enum StoreType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The customer obtained the app from the App Store.
    /// </summary>
    [EnumMember(Value = "CONSUMER")]
    Consumer
}
