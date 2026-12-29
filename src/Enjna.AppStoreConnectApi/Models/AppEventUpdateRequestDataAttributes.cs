using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes an in-app event.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appeventupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppEventUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The name that you know the event by in App Store Connect, up to 64 characters. People don't
    /// see it. Each event of an app needs a different one.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The kind of event, which the App Store shows above its name.
    /// </summary>
    [JsonPropertyName("badge")]
    public AppEventBadge? Badge { get => Get<AppEventBadge?>(); set => Set(value); }

    /// <summary>
    /// The link that opens the event in the app, for people who tap Open. A universal link or a
    /// custom URL.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("deepLink")]
    public string? DeepLink { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// Whether people have to buy something to take part, which the App Store shows on the page of
    /// the event: <c>NO_COST_ASSOCIATED</c> or <c>IN_APP_PURCHASE</c>. In an app with a
    /// subscription, that is only a purchase on top of the subscription. Apple gives these values
    /// in a sentence and not as a list, so this is a string.
    /// </summary>
    [JsonPropertyName("purchaseRequirement")]
    public string? PurchaseRequirement { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The language to show people when the event isn't localized in theirs, such as <c>en-US</c>.
    /// The event needs a localization in it.
    /// </summary>
    [JsonPropertyName("primaryLocale")]
    public string? PrimaryLocale { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// Whether the event comes before the other events of the app on its product page.
    /// </summary>
    [JsonPropertyName("priority")]
    public AppEventPriority? Priority { get => Get<AppEventPriority?>(); set => Set(value); }

    /// <summary>
    /// The people the event is for, which the App Store uses for its recommendations.
    /// </summary>
    [JsonPropertyName("purpose")]
    public AppEventPurpose? Purpose { get => Get<AppEventPurpose?>(); set => Set(value); }

    /// <summary>
    /// When and where the event appears on the App Store. A second schedule can give some
    /// territories other times, but the start times have to be within 48 hours of each other. Apple
    /// doesn't say what happens to a schedule you leave out, so send them all.
    /// </summary>
    [JsonPropertyName("territorySchedules")]
    public AppEventUpdateRequestDataAttributesTerritorySchedules[]? TerritorySchedules { get => Get<AppEventUpdateRequestDataAttributesTerritorySchedules[]?>(); set => Set(value); }
}
