using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Whether people can get an app in a territory, and what stops them if not.
/// </summary>
/// <remarks>
/// Apple lists these values without describing them. The descriptions here follow their names, and
/// the statuses on Apple's help page. GRAC is the Game Rating and Administration Committee of the
/// Republic of Korea.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/territoryavailability/attributes-data.dictionary"/>
/// <seealso href="https://developer.apple.com/help/app-store-connect/reference/app-information/app-and-submission-statuses"/>
[JsonConverter(typeof(JsonEnumMemberConverter<TerritoryAvailabilityContentStatus>))]
public enum TerritoryAvailabilityContentStatus
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// People can get the app in the territory.
    /// </summary>
    [EnumMember(Value = "AVAILABLE")]
    Available,

    /// <summary>
    /// People can pre-order the app in the territory, and it has a release date.
    /// </summary>
    [EnumMember(Value = "AVAILABLE_FOR_PREORDER_ON_DATE")]
    AvailableForPreorderOnDate,

    /// <summary>
    /// Apple is taking the app off the App Store in the territory, which can take 24 hours.
    /// </summary>
    [EnumMember(Value = "PROCESSING_TO_NOT_AVAILABLE")]
    ProcessingToNotAvailable,

    /// <summary>
    /// Apple is putting the app on the App Store in the territory, which can take 24 hours.
    /// </summary>
    [EnumMember(Value = "PROCESSING_TO_AVAILABLE")]
    ProcessingToAvailable,

    /// <summary>
    /// Apple is publishing the pre-order in the territory, which can take 24 hours.
    /// </summary>
    [EnumMember(Value = "PROCESSING_TO_PRE_ORDER")]
    ProcessingToPreOrder,

    /// <summary>
    /// The app becomes available in the territory when you release it. It hasn't been released
    /// anywhere.
    /// </summary>
    [EnumMember(Value = "AVAILABLE_FOR_SALE_UNRELEASED_APP")]
    AvailableForSaleUnreleasedApp,

    /// <summary>
    /// The pre-order is published in the territory when you release a version. The app hasn't been
    /// released anywhere.
    /// </summary>
    [EnumMember(Value = "PREORDER_ON_UNRELEASED_APP")]
    PreorderOnUnreleasedApp,

    /// <summary>
    /// People can pre-order the app in the territory.
    /// </summary>
    [EnumMember(Value = "AVAILABLE_FOR_PREORDER")]
    AvailableForPreorder,

    /// <summary>
    /// The app has no age rating.
    /// </summary>
    [EnumMember(Value = "MISSING_RATING")]
    MissingRating,

    /// <summary>
    /// The territory doesn't allow the age rating of the app.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_RESTRICTED_RATING")]
    CannotSellRestrictedRating,

    /// <summary>
    /// You haven't given the tax information that Brazil needs.
    /// </summary>
    [EnumMember(Value = "BRAZIL_REQUIRED_TAX_ID")]
    BrazilRequiredTaxId,

    /// <summary>
    /// The app has no Real Money Gambling (RMG) verification, so it isn't for sale in Brazil.
    /// </summary>
    [EnumMember(Value = "BRAZIL_GAMBLING_NOT_VERIFIED")]
    BrazilGamblingNotVerified,

    /// <summary>
    /// You haven't given the game registration number (GRN) that China mainland needs.
    /// </summary>
    [EnumMember(Value = "MISSING_GRN")]
    MissingGrn,

    /// <summary>
    /// The game registration number (GRN) for China mainland isn't verified.
    /// </summary>
    [EnumMember(Value = "UNVERIFIED_GRN")]
    UnverifiedGrn,

    /// <summary>
    /// The Internet Content Provider (ICP) filing number for China mainland, or the app's metadata,
    /// doesn't match what you filed.
    /// </summary>
    [EnumMember(Value = "ICP_NUMBER_INVALID")]
    IcpNumberInvalid,

    /// <summary>
    /// You haven't given the Internet Content Provider (ICP) filing number that China mainland
    /// needs.
    /// </summary>
    [EnumMember(Value = "ICP_NUMBER_MISSING")]
    IcpNumberMissing,

    /// <summary>
    /// You haven't said whether you are a trader, which the Digital Services Act of the European
    /// Union asks.
    /// </summary>
    [EnumMember(Value = "TRADER_STATUS_NOT_PROVIDED")]
    TraderStatusNotProvided,

    /// <summary>
    /// Apple couldn't verify your trader status.
    /// </summary>
    [EnumMember(Value = "TRADER_STATUS_VERIFICATION_FAILED")]
    TraderStatusVerificationFailed,

    /// <summary>
    /// The verification of your trader status has no result.
    /// </summary>
    [EnumMember(Value = "TRADER_STATUS_VERIFICATION_STATUS_MISSING")]
    TraderStatusVerificationStatusMissing,

    /// <summary>
    /// The territory doesn't allow apps rated 17+.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_SEVENTEEN_PLUS_APPS")]
    CannotSellSeventeenPlusApps,

    /// <summary>
    /// The territory doesn't allow sexually explicit apps.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_SEXUALLY_EXPLICIT")]
    CannotSellSexuallyExplicit,

    /// <summary>
    /// The territory doesn't allow games that aren't for iOS.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_NON_IOS_GAMES")]
    CannotSellNonIosGames,

    /// <summary>
    /// The territory doesn't allow games rated 17+.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_SEVENTEEN_PLUS_GAMES")]
    CannotSellSeventeenPlusGames,

    /// <summary>
    /// The territory doesn't allow casino apps.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_CASINO")]
    CannotSellCasino,

    /// <summary>
    /// The territory doesn't allow casino apps without a GRAC rating.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_CASINO_WITHOUT_GRAC")]
    CannotSellCasinoWithoutGrac,

    /// <summary>
    /// The territory doesn't allow casino apps without age verification.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_CASINO_WITHOUT_AGE_VERIFICATION")]
    CannotSellCasinoWithoutAgeVerification,

    /// <summary>
    /// The territory doesn't allow apps that are only for adults.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_ADULT_ONLY")]
    CannotSellAdultOnly,

    /// <summary>
    /// The territory doesn't allow gambling and contests.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_GAMBLING_CONTESTS")]
    CannotSellGamblingContests,

    /// <summary>
    /// The territory doesn't allow gambling.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_GAMBLING")]
    CannotSellGambling,

    /// <summary>
    /// The territory doesn't allow contests.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_CONTESTS")]
    CannotSellContests,

    /// <summary>
    /// The territory doesn't allow apps rated 19+ without a GRAC rating.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_NINETEEN_PLUS_WITHOUT_GRAC")]
    CannotSellNineteenPlusWithoutGrac,

    /// <summary>
    /// The app can't be sold in the territory.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL")]
    CannotSell,

    /// <summary>
    /// The territory doesn't allow frequent or intense gambling.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_FREQUENT_INTENSE_GAMBLING")]
    CannotSellFrequentIntenseGambling,

    /// <summary>
    /// The territory doesn't allow frequent or intense alcohol, tobacco or drug content.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_FREQUENT_INTENSE_ALCOHOL_TOBACCO_DRUGS")]
    CannotSellFrequentIntenseAlcoholTobaccoDrugs,

    /// <summary>
    /// The territory doesn't allow frequent or intense violence.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_FREQUENT_INTENSE_VIOLENCE")]
    CannotSellFrequentIntenseViolence,

    /// <summary>
    /// The territory doesn't allow frequent or intense sexual content or nudity.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_FREQUENT_INTENSE_SEXUAL_CONTENT_NUDITY")]
    CannotSellFrequentIntenseSexualContentNudity,

    /// <summary>
    /// The territory doesn't allow even infrequent or mild alcohol, tobacco or drug content.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_INFREQUENT_MILD_ALCOHOL_TOBACCO_DRUGS")]
    CannotSellInfrequentMildAlcoholTobaccoDrugs,

    /// <summary>
    /// The territory doesn't allow even infrequent or mild sexual content or nudity.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_INFREQUENT_MILD_SEXUAL_CONTENT_NUDITY")]
    CannotSellInfrequentMildSexualContentNudity,

    /// <summary>
    /// The territory doesn't allow an answer of frequent or intense in the age rating declaration.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_FREQUENT_INTENSE")]
    CannotSellFrequentIntense,

    /// <summary>
    /// The territory doesn't allow an answer of frequent or intense in the age rating declaration
    /// without a GRAC rating.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_FREQUENT_INTENSE_WITHOUT_GRAC")]
    CannotSellFrequentIntenseWithoutGrac,

    /// <summary>
    /// The territory doesn't allow frequent gambling.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_FREQUENT_GAMBLING")]
    CannotSellFrequentGambling,

    /// <summary>
    /// The territory doesn't allow frequent alcohol, tobacco or drug content.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_FREQUENT_ALCOHOL_TOBACCO_DRUGS")]
    CannotSellFrequentAlcoholTobaccoDrugs,

    /// <summary>
    /// The territory doesn't allow frequent violence.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_FREQUENT_VIOLENCE")]
    CannotSellFrequentViolence,

    /// <summary>
    /// The territory doesn't allow frequent sexual content or nudity.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_FREQUENT_SEXUAL_CONTENT_NUDITY")]
    CannotSellFrequentSexualContentNudity,

    /// <summary>
    /// The territory doesn't allow even infrequent alcohol, tobacco or drug content.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_INFREQUENT_ALCOHOL_TOBACCO_DRUGS")]
    CannotSellInfrequentAlcoholTobaccoDrugs,

    /// <summary>
    /// The territory doesn't allow even infrequent sexual content or nudity.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_INFREQUENT_SEXUAL_CONTENT_NUDITY")]
    CannotSellInfrequentSexualContentNudity,

    /// <summary>
    /// The territory doesn't allow an answer of frequent in the age rating declaration.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_FREQUENT")]
    CannotSellFrequent,

    /// <summary>
    /// The territory doesn't allow an answer of frequent in the age rating declaration without a
    /// GRAC rating.
    /// </summary>
    [EnumMember(Value = "CANNOT_SELL_FREQUENT_WITHOUT_GRAC")]
    CannotSellFrequentWithoutGrac
}
