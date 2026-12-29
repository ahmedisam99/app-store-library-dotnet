using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// The ages that an app in the Kids category is made for.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/kidsageband"/>
[JsonConverter(typeof(JsonEnumMemberConverter<KidsAgeBand>))]
public enum KidsAgeBand
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Ages 5 and under.
    /// </summary>
    [EnumMember(Value = "FIVE_AND_UNDER")]
    FiveAndUnder,

    /// <summary>
    /// Ages 6 to 8.
    /// </summary>
    [EnumMember(Value = "SIX_TO_EIGHT")]
    SixToEight,

    /// <summary>
    /// Ages 9 to 11.
    /// </summary>
    [EnumMember(Value = "NINE_TO_ELEVEN")]
    NineToEleven
}
