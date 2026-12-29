using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// The kind of business that an advanced App Clip experience is for.
/// </summary>
/// <remarks>
/// Apple lists these values without describing them.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperience/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppClipAdvancedExperienceBusinessCategory>))]
public enum AppClipAdvancedExperienceBusinessCategory
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Cars and other vehicles.
    /// </summary>
    [EnumMember(Value = "AUTOMOTIVE")]
    Automotive,

    /// <summary>
    /// Beauty.
    /// </summary>
    [EnumMember(Value = "BEAUTY")]
    Beauty,

    /// <summary>
    /// Bikes.
    /// </summary>
    [EnumMember(Value = "BIKES")]
    Bikes,

    /// <summary>
    /// Books.
    /// </summary>
    [EnumMember(Value = "BOOKS")]
    Books,

    /// <summary>
    /// Casinos.
    /// </summary>
    [EnumMember(Value = "CASINO")]
    Casino,

    /// <summary>
    /// Education.
    /// </summary>
    [EnumMember(Value = "EDUCATION")]
    Education,

    /// <summary>
    /// Education in Japan.
    /// </summary>
    [EnumMember(Value = "EDUCATION_JAPAN")]
    EducationJapan,

    /// <summary>
    /// Entertainment.
    /// </summary>
    [EnumMember(Value = "ENTERTAINMENT")]
    Entertainment,

    /// <summary>
    /// Charging of electric vehicles.
    /// </summary>
    [EnumMember(Value = "EV_CHARGER")]
    EvCharger,

    /// <summary>
    /// Financial services, in US dollars.
    /// </summary>
    [EnumMember(Value = "FINANCIAL_USD")]
    FinancialUsd,

    /// <summary>
    /// Financial services, in Chinese yuan.
    /// </summary>
    [EnumMember(Value = "FINANCIAL_CNY")]
    FinancialCny,

    /// <summary>
    /// Financial services, in British pounds.
    /// </summary>
    [EnumMember(Value = "FINANCIAL_GBP")]
    FinancialGbp,

    /// <summary>
    /// Financial services, in Japanese yen.
    /// </summary>
    [EnumMember(Value = "FINANCIAL_JPY")]
    FinancialJpy,

    /// <summary>
    /// Financial services, in euros.
    /// </summary>
    [EnumMember(Value = "FINANCIAL_EUR")]
    FinancialEur,

    /// <summary>
    /// Fitness.
    /// </summary>
    [EnumMember(Value = "FITNESS")]
    Fitness,

    /// <summary>
    /// Food and drink.
    /// </summary>
    [EnumMember(Value = "FOOD_AND_DRINK")]
    FoodAndDrink,

    /// <summary>
    /// Gas stations.
    /// </summary>
    [EnumMember(Value = "GAS")]
    Gas,

    /// <summary>
    /// Groceries.
    /// </summary>
    [EnumMember(Value = "GROCERY")]
    Grocery,

    /// <summary>
    /// Health and medical care.
    /// </summary>
    [EnumMember(Value = "HEALTH_AND_MEDICAL")]
    HealthAndMedical,

    /// <summary>
    /// Hotels and travel.
    /// </summary>
    [EnumMember(Value = "HOTEL_AND_TRAVEL")]
    HotelAndTravel,

    /// <summary>
    /// Music.
    /// </summary>
    [EnumMember(Value = "MUSIC")]
    Music,

    /// <summary>
    /// Parking.
    /// </summary>
    [EnumMember(Value = "PARKING")]
    Parking,

    /// <summary>
    /// Services for pets.
    /// </summary>
    [EnumMember(Value = "PET_SERVICES")]
    PetServices,

    /// <summary>
    /// Professional services.
    /// </summary>
    [EnumMember(Value = "PROFESSIONAL_SERVICES")]
    ProfessionalServices,

    /// <summary>
    /// Shopping.
    /// </summary>
    [EnumMember(Value = "SHOPPING")]
    Shopping,

    /// <summary>
    /// Tickets.
    /// </summary>
    [EnumMember(Value = "TICKETING")]
    Ticketing,

    /// <summary>
    /// Public transport.
    /// </summary>
    [EnumMember(Value = "TRANSIT")]
    Transit
}
