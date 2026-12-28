using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// The unit and format a leaderboard shows its scores in.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardformatter"/>
[JsonConverter(typeof(JsonEnumMemberConverter<GameCenterLeaderboardFormatter>))]
public enum GameCenterLeaderboardFormatter
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// A whole number.
    /// </summary>
    [EnumMember(Value = "INTEGER")]
    Integer,

    /// <summary>
    /// A number with one decimal place.
    /// </summary>
    [EnumMember(Value = "DECIMAL_POINT_1_PLACE")]
    DecimalPoint1Place,

    /// <summary>
    /// A number with two decimal places.
    /// </summary>
    [EnumMember(Value = "DECIMAL_POINT_2_PLACE")]
    DecimalPoint2Place,

    /// <summary>
    /// A number with three decimal places.
    /// </summary>
    [EnumMember(Value = "DECIMAL_POINT_3_PLACE")]
    DecimalPoint3Place,

    /// <summary>
    /// An elapsed time, to the hundredth of a second.
    /// </summary>
    [EnumMember(Value = "ELAPSED_TIME_CENTISECOND")]
    ElapsedTimeCentisecond,

    /// <summary>
    /// An elapsed time, to the minute.
    /// </summary>
    [EnumMember(Value = "ELAPSED_TIME_MINUTE")]
    ElapsedTimeMinute,

    /// <summary>
    /// An elapsed time, to the second.
    /// </summary>
    [EnumMember(Value = "ELAPSED_TIME_SECOND")]
    ElapsedTimeSecond,

    /// <summary>
    /// An amount in pounds, with decimals.
    /// </summary>
    [EnumMember(Value = "MONEY_POUND_DECIMAL")]
    MoneyPoundDecimal,

    /// <summary>
    /// A whole amount in pounds.
    /// </summary>
    [EnumMember(Value = "MONEY_POUND")]
    MoneyPound,

    /// <summary>
    /// An amount in dollars, with decimals.
    /// </summary>
    [EnumMember(Value = "MONEY_DOLLAR_DECIMAL")]
    MoneyDollarDecimal,

    /// <summary>
    /// A whole amount in dollars.
    /// </summary>
    [EnumMember(Value = "MONEY_DOLLAR")]
    MoneyDollar,

    /// <summary>
    /// An amount in euros, with decimals.
    /// </summary>
    [EnumMember(Value = "MONEY_EURO_DECIMAL")]
    MoneyEuroDecimal,

    /// <summary>
    /// A whole amount in euros.
    /// </summary>
    [EnumMember(Value = "MONEY_EURO")]
    MoneyEuro,

    /// <summary>
    /// An amount in francs, with decimals.
    /// </summary>
    [EnumMember(Value = "MONEY_FRANC_DECIMAL")]
    MoneyFrancDecimal,

    /// <summary>
    /// A whole amount in francs.
    /// </summary>
    [EnumMember(Value = "MONEY_FRANC")]
    MoneyFranc,

    /// <summary>
    /// An amount in kroner, with decimals.
    /// </summary>
    [EnumMember(Value = "MONEY_KRONER_DECIMAL")]
    MoneyKronerDecimal,

    /// <summary>
    /// A whole amount in kroner.
    /// </summary>
    [EnumMember(Value = "MONEY_KRONER")]
    MoneyKroner,

    /// <summary>
    /// A whole amount in yen.
    /// </summary>
    [EnumMember(Value = "MONEY_YEN")]
    MoneyYen
}
