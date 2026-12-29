using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Events resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appevent/attributes-data.dictionary"/>
public sealed class AppEventAttributes
{
    /// <summary>
    /// The name that you know the event by in App Store Connect, up to 64 characters. People don't
    /// see it.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get; set; }

    /// <summary>
    /// The kind of event, which the App Store shows above its name.
    /// </summary>
    [JsonPropertyName("badge")]
    public AppEventBadge? Badge { get; set; }

    /// <summary>
    /// Where the event sits in the App Review workflow, or whether it is on the App Store.
    /// </summary>
    [JsonPropertyName("eventState")]
    public AppEventState? EventState { get; set; }

    /// <summary>
    /// The link that opens the event in the app, for people who tap Open. A universal link or a
    /// custom URL.
    /// </summary>
    [JsonPropertyName("deepLink")]
    public string? DeepLink { get; set; }

    /// <summary>
    /// Whether people have to buy something to take part, which the App Store shows on the page of
    /// the event: <c>NO_COST_ASSOCIATED</c> or <c>IN_APP_PURCHASE</c>. In an app with a
    /// subscription, that is only a purchase on top of the subscription. Apple gives these values
    /// in a sentence and not as a list, so this is a string.
    /// </summary>
    [JsonPropertyName("purchaseRequirement")]
    public string? PurchaseRequirement { get; set; }

    /// <summary>
    /// The language to show people when the event isn't localized in theirs, such as <c>en-US</c>.
    /// </summary>
    [JsonPropertyName("primaryLocale")]
    public string? PrimaryLocale { get; set; }

    /// <summary>
    /// Whether the event comes before the other events of the app on its product page.
    /// </summary>
    [JsonPropertyName("priority")]
    public AppEventPriority? Priority { get; set; }

    /// <summary>
    /// The people the event is for, which the App Store uses for its recommendations.
    /// </summary>
    [JsonPropertyName("purpose")]
    public AppEventPurpose? Purpose { get; set; }

    /// <summary>
    /// When and where the event appears on the App Store.
    /// </summary>
    [JsonPropertyName("territorySchedules")]
    public AppEventAttributesTerritorySchedules[]? TerritorySchedules { get; set; }

    /// <summary>
    /// The earlier schedules of the event.
    /// </summary>
    [JsonPropertyName("archivedTerritorySchedules")]
    public AppEventAttributesArchivedTerritorySchedules[]? ArchivedTerritorySchedules { get; set; }
}
