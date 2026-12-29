using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// An age rating you choose in place of the one App Store Connect works out from your answers.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ageratingdeclaration/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AgeRatingOverrideV2>))]
public enum AgeRatingOverrideV2
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Keep the rating that App Store Connect works out.
    /// </summary>
    [EnumMember(Value = "NONE")]
    None,

    /// <summary>
    /// Rate the app 9+.
    /// </summary>
    [EnumMember(Value = "NINE_PLUS")]
    NinePlus,

    /// <summary>
    /// Rate the app 13+.
    /// </summary>
    [EnumMember(Value = "THIRTEEN_PLUS")]
    ThirteenPlus,

    /// <summary>
    /// Rate the app 16+.
    /// </summary>
    [EnumMember(Value = "SIXTEEN_PLUS")]
    SixteenPlus,

    /// <summary>
    /// Rate the app 18+.
    /// </summary>
    [EnumMember(Value = "EIGHTEEN_PLUS")]
    EighteenPlus,

    /// <summary>
    /// Leave the app unrated. The App Store doesn't publish an unrated app. It can still go on an
    /// alternative app marketplace or a website.
    /// </summary>
    [EnumMember(Value = "UNRATED")]
    Unrated
}
