using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// The age rating of an app as the App Store shows it. Which ones a territory uses depends on its
/// own rules.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreagerating"/>
/// <seealso href="https://developer.apple.com/help/app-store-connect/reference/app-information/age-ratings-values-and-definitions"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppStoreAgeRating>))]
public enum AppStoreAgeRating
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Livre, or suitable for all ages, for Brazil.
    /// </summary>
    [EnumMember(Value = "L")]
    L,

    /// <summary>
    /// ALL, or suitable for everyone, for the Republic of Korea.
    /// </summary>
    [EnumMember(Value = "ALL")]
    All,

    /// <summary>
    /// 00+, or all ages, for Vietnam.
    /// </summary>
    [EnumMember(Value = "ZERO_ZERO")]
    ZeroZero,

    /// <summary>
    /// 1+.
    /// </summary>
    [EnumMember(Value = "ONE_PLUS")]
    OnePlus,

    /// <summary>
    /// 2+.
    /// </summary>
    [EnumMember(Value = "TWO_PLUS")]
    TwoPlus,

    /// <summary>
    /// 3+.
    /// </summary>
    [EnumMember(Value = "THREE_PLUS")]
    ThreePlus,

    /// <summary>
    /// 4+.
    /// </summary>
    [EnumMember(Value = "FOUR_PLUS")]
    FourPlus,

    /// <summary>
    /// 5+.
    /// </summary>
    [EnumMember(Value = "FIVE_PLUS")]
    FivePlus,

    /// <summary>
    /// 6+.
    /// </summary>
    [EnumMember(Value = "SIX_PLUS")]
    SixPlus,

    /// <summary>
    /// 7+.
    /// </summary>
    [EnumMember(Value = "SEVEN_PLUS")]
    SevenPlus,

    /// <summary>
    /// 8+.
    /// </summary>
    [EnumMember(Value = "EIGHT_PLUS")]
    EightPlus,

    /// <summary>
    /// 9+.
    /// </summary>
    [EnumMember(Value = "NINE_PLUS")]
    NinePlus,

    /// <summary>
    /// 10+.
    /// </summary>
    [EnumMember(Value = "TEN_PLUS")]
    TenPlus,

    /// <summary>
    /// 11+.
    /// </summary>
    [EnumMember(Value = "ELEVEN_PLUS")]
    ElevenPlus,

    /// <summary>
    /// 12+.
    /// </summary>
    [EnumMember(Value = "TWELVE_PLUS")]
    TwelvePlus,

    /// <summary>
    /// 13+.
    /// </summary>
    [EnumMember(Value = "THIRTEEN_PLUS")]
    ThirteenPlus,

    /// <summary>
    /// 14+.
    /// </summary>
    [EnumMember(Value = "FOURTEEN_PLUS")]
    FourteenPlus,

    /// <summary>
    /// 15+.
    /// </summary>
    [EnumMember(Value = "FIFTEEN_PLUS")]
    FifteenPlus,

    /// <summary>
    /// 16+.
    /// </summary>
    [EnumMember(Value = "SIXTEEN_PLUS")]
    SixteenPlus,

    /// <summary>
    /// 17+.
    /// </summary>
    [EnumMember(Value = "SEVENTEEN_PLUS")]
    SeventeenPlus,

    /// <summary>
    /// 18+.
    /// </summary>
    [EnumMember(Value = "EIGHTEEN_PLUS")]
    EighteenPlus,

    /// <summary>
    /// 19+.
    /// </summary>
    [EnumMember(Value = "NINETEEN_PLUS")]
    NineteenPlus,

    /// <summary>
    /// 20+.
    /// </summary>
    [EnumMember(Value = "TWENTY_PLUS")]
    TwentyPlus,

    /// <summary>
    /// 21+.
    /// </summary>
    [EnumMember(Value = "TWENTY_ONE_PLUS")]
    TwentyOnePlus,

    /// <summary>
    /// Unrated. The App Store doesn't publish an unrated app.
    /// </summary>
    [EnumMember(Value = "UNRATED")]
    Unrated
}
