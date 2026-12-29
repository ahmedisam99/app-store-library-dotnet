using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What the App Clip offers at its place, which Apple Maps shows on the button of the place.
/// </summary>
/// <remarks>
/// Apple lists these values without describing them.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperience/attributes-data.dictionary/place-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppClipAdvancedExperiencePlaceMapAction>))]
public enum AppClipAdvancedExperiencePlaceMapAction
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Buy tickets.
    /// </summary>
    [EnumMember(Value = "BUY_TICKETS")]
    BuyTickets,

    /// <summary>
    /// View the availability.
    /// </summary>
    [EnumMember(Value = "VIEW_AVAILABILITY")]
    ViewAvailability,

    /// <summary>
    /// View the prices.
    /// </summary>
    [EnumMember(Value = "VIEW_PRICING")]
    ViewPricing,

    /// <summary>
    /// Book a hotel room.
    /// </summary>
    [EnumMember(Value = "HOTEL_BOOK_ROOM")]
    HotelBookRoom,

    /// <summary>
    /// Reserve a parking space.
    /// </summary>
    [EnumMember(Value = "PARKING_RESERVE_PARKING")]
    ParkingReserveParking,

    /// <summary>
    /// Join the waitlist of a restaurant.
    /// </summary>
    [EnumMember(Value = "RESTAURANT_JOIN_WAITLIST")]
    RestaurantJoinWaitlist,

    /// <summary>
    /// Order food to be delivered.
    /// </summary>
    [EnumMember(Value = "RESTAURANT_ORDER_DELIVERY")]
    RestaurantOrderDelivery,

    /// <summary>
    /// Order food.
    /// </summary>
    [EnumMember(Value = "RESTAURANT_ORDER_FOOD")]
    RestaurantOrderFood,

    /// <summary>
    /// Order food to take away.
    /// </summary>
    [EnumMember(Value = "RESTAURANT_ORDER_TAKEOUT")]
    RestaurantOrderTakeout,

    /// <summary>
    /// Reserve a table.
    /// </summary>
    [EnumMember(Value = "RESTAURANT_RESERVATION")]
    RestaurantReservation,

    /// <summary>
    /// Schedule an appointment.
    /// </summary>
    [EnumMember(Value = "SCHEDULE_APPOINTMENT")]
    ScheduleAppointment,

    /// <summary>
    /// View the menu.
    /// </summary>
    [EnumMember(Value = "RESTAURANT_VIEW_MENU")]
    RestaurantViewMenu,

    /// <summary>
    /// See what a theater is playing.
    /// </summary>
    [EnumMember(Value = "THEATER_NOW_PLAYING")]
    TheaterNowPlaying,

    /// <summary>
    /// Book a flight.
    /// </summary>
    [EnumMember(Value = "AIRLINE_BOOK_TRAVEL")]
    AirlineBookTravel,

    /// <summary>
    /// Check in for a flight.
    /// </summary>
    [EnumMember(Value = "AIRLINE_CHECK_IN")]
    AirlineCheckIn,

    /// <summary>
    /// See the status of a flight.
    /// </summary>
    [EnumMember(Value = "AIRLINE_FLIGHT_STATUS")]
    AirlineFlightStatus,

    /// <summary>
    /// Apply.
    /// </summary>
    [EnumMember(Value = "APPLY")]
    Apply,

    /// <summary>
    /// Book.
    /// </summary>
    [EnumMember(Value = "BOOK")]
    Book,

    /// <summary>
    /// Book activities.
    /// </summary>
    [EnumMember(Value = "BOOK_ACTIVITIES")]
    BookActivities,

    /// <summary>
    /// Book rides.
    /// </summary>
    [EnumMember(Value = "BOOK_RIDES")]
    BookRides,

    /// <summary>
    /// Book tee times.
    /// </summary>
    [EnumMember(Value = "BOOK_TEETIMES")]
    BookTeetimes,

    /// <summary>
    /// Book tours.
    /// </summary>
    [EnumMember(Value = "BOOK_TOURS")]
    BookTours,

    /// <summary>
    /// See the open jobs.
    /// </summary>
    [EnumMember(Value = "CAREERS")]
    Careers,

    /// <summary>
    /// Charge an electric vehicle.
    /// </summary>
    [EnumMember(Value = "CHARGE_EV")]
    ChargeEv,

    /// <summary>
    /// Get coupons.
    /// </summary>
    [EnumMember(Value = "COUPONS")]
    Coupons,

    /// <summary>
    /// Donate.
    /// </summary>
    [EnumMember(Value = "DONATE")]
    Donate,

    /// <summary>
    /// See events.
    /// </summary>
    [EnumMember(Value = "EVENTS")]
    Events,

    /// <summary>
    /// See shows.
    /// </summary>
    [EnumMember(Value = "EVENTS_SHOWS")]
    EventsShows,

    /// <summary>
    /// See sports events.
    /// </summary>
    [EnumMember(Value = "EVENTS_SPORTS")]
    EventsSports,

    /// <summary>
    /// Buy a gift card.
    /// </summary>
    [EnumMember(Value = "GIFT_CARD")]
    GiftCard,

    /// <summary>
    /// See what a hotel offers.
    /// </summary>
    [EnumMember(Value = "HOTEL_AMENITIES")]
    HotelAmenities,

    /// <summary>
    /// Join.
    /// </summary>
    [EnumMember(Value = "JOIN")]
    Join,

    /// <summary>
    /// See the free parking spaces.
    /// </summary>
    [EnumMember(Value = "PARKING_AVAILABLE")]
    ParkingAvailable,

    /// <summary>
    /// Order food to pick up.
    /// </summary>
    [EnumMember(Value = "RESTAURANT_PICKUP")]
    RestaurantPickup,

    /// <summary>
    /// Get a quote for a service.
    /// </summary>
    [EnumMember(Value = "RETAIL_SERVICE_QUOTE")]
    RetailServiceQuote,

    /// <summary>
    /// Shop with delivery.
    /// </summary>
    [EnumMember(Value = "RETAIL_STORE_DELIVERY")]
    RetailStoreDelivery,

    /// <summary>
    /// Shop with pickup at the store.
    /// </summary>
    [EnumMember(Value = "RETAIL_STORE_PICKUP")]
    RetailStorePickup,

    /// <summary>
    /// Shop.
    /// </summary>
    [EnumMember(Value = "RETAIL_STORE_SHOP")]
    RetailStoreShop,

    /// <summary>
    /// See the services.
    /// </summary>
    [EnumMember(Value = "SERVICES")]
    Services,

    /// <summary>
    /// Get support.
    /// </summary>
    [EnumMember(Value = "SUPPORT")]
    Support,

    /// <summary>
    /// Pay for parking.
    /// </summary>
    [EnumMember(Value = "PAY_TO_PARK")]
    PayToPark
}
