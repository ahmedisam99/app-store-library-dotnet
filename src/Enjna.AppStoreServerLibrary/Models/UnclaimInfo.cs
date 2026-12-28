using System.Text.Json.Serialization;
using Enjna.AppStoreServerLibrary.Models.Enums;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The payload data that identifies the seat claims the App Store unclaimed in a group subscription that uses developer-hosted invitations.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreservernotifications/unclaiminfo"/>
public sealed class UnclaimInfo
{
    /// <summary>
    /// The unique identifier of the app that the notification applies to.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreservernotifications/appappleid"/>
    [JsonPropertyName("appAppleId")]
    public long? AppAppleId { get; set; }

    /// <summary>
    /// The bundle identifier of the app.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreservernotifications/bundleid"/>
    [JsonPropertyName("bundleId")]
    public string? BundleId { get; set; }

    /// <summary>
    /// The server environment that the notification applies to, either sandbox or production.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreservernotifications/environment"/>
    [JsonPropertyName("environment")]
    public AppStoreEnvironment? Environment { get; set; }

    /// <summary>
    /// The original transaction identifier of the group purchaser's subscription.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreservernotifications/originaltransactionid"/>
    [JsonPropertyName("originalTransactionId")]
    public string? OriginalTransactionId { get; set; }

    /// <summary>
    /// The identifiers of the seat claims that the App Store unclaimed. Revoke access for the customers in these seats.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreservernotifications/unclaimseatids"/>
    [JsonPropertyName("unclaimSeatIds")]
    public string[]? UnclaimSeatIds { get; set; }
}
