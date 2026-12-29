using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Sandbox Testers resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/sandboxtesterv2/attributes-data.dictionary"/>
public sealed class SandboxTesterV2Attributes
{
    /// <summary>
    /// The first name of the account.
    /// </summary>
    [JsonPropertyName("firstName")]
    public string? FirstName { get; set; }

    /// <summary>
    /// The last name of the account.
    /// </summary>
    [JsonPropertyName("lastName")]
    public string? LastName { get; set; }

    /// <summary>
    /// The email address the account signs in with.
    /// </summary>
    [JsonPropertyName("acAccountName")]
    public string? AcAccountName { get; set; }

    /// <summary>
    /// The App Store country or region the account buys in.
    /// </summary>
    [JsonPropertyName("territory")]
    public TerritoryCode? Territory { get; set; }

    /// <summary>
    /// Whether the account can test Apple Pay.
    /// </summary>
    [JsonPropertyName("applePayCompatible")]
    public bool? ApplePayCompatible { get; set; }

    /// <summary>
    /// Whether purchases are interrupted, as they are when a customer first has to agree to new
    /// terms.
    /// </summary>
    [JsonPropertyName("interruptPurchases")]
    public bool? InterruptPurchases { get; set; }

    /// <summary>
    /// How fast the subscriptions of the account renew.
    /// </summary>
    [JsonPropertyName("subscriptionRenewalRate")]
    public SandboxTesterSubscriptionRenewalRate? SubscriptionRenewalRate { get; set; }
}
