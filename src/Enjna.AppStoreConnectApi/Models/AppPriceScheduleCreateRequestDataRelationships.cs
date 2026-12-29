using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that sets the price schedule of an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/apppriceschedulecreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppPriceScheduleCreateRequestDataRelationships
{
    /// <summary>
    /// The app whose price schedule you are setting, of type <c>apps</c>. This relationship is
    /// required.
    /// </summary>
    [JsonPropertyName("app")]
    public required RelationshipDeclaration App { get; set; }

    /// <summary>
    /// The territory whose price the App Store converts into the price of every territory you leave
    /// out, of type <c>territories</c>. For an app that has prices, send the one it has, which
    /// <see cref="AppStoreConnectAPIClient.GetBaseTerritoryForAppPriceScheduleAsync"/> reads.
    /// Another one changes those prices immediately, and in-app purchases that follow the app's
    /// base territory change with it. This relationship is required.
    /// </summary>
    [JsonPropertyName("baseTerritory")]
    public required RelationshipDeclaration BaseTerritory { get; set; }

    /// <summary>
    /// The prices you set by hand, of type <c>appPrices</c>, each pointing at an
    /// <see cref="AppPriceV2InlineCreate"/> in the request's <c>included</c> array. The base
    /// territory always needs one. This relationship is required.
    /// </summary>
    [JsonPropertyName("manualPrices")]
    public required RelationshipDeclarationList ManualPrices { get; set; }
}
