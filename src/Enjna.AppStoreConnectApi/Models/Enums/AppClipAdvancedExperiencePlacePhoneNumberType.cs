using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// The kind of a phone number.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperience/attributes-data.dictionary/place-data.dictionary/phonenumber-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppClipAdvancedExperiencePlacePhoneNumberType>))]
public enum AppClipAdvancedExperiencePlacePhoneNumberType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// A fax number.
    /// </summary>
    [EnumMember(Value = "FAX")]
    Fax,

    /// <summary>
    /// A landline.
    /// </summary>
    [EnumMember(Value = "LANDLINE")]
    Landline,

    /// <summary>
    /// A mobile number.
    /// </summary>
    [EnumMember(Value = "MOBILE")]
    Mobile,

    /// <summary>
    /// A number that is free to call.
    /// </summary>
    [EnumMember(Value = "TOLLFREE")]
    Tollfree
}
