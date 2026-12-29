using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a sandbox tester.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/sandboxtesterv2updaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class SandboxTesterV2UpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The App Store country or region the account buys in. The tester has to sign in again on
    /// their device after a change. App Store Connect Help says that an account in a Sandbox Test
    /// Family has to leave it first.
    /// </summary>
    [JsonPropertyName("territory")]
    public TerritoryCode? Territory { get => Get<TerritoryCode?>(); set => Set(value); }

    /// <summary>
    /// Whether purchases are interrupted, as they are when a customer first has to agree to new
    /// terms. It goes on until you turn it off, or the tester agrees to the terms on their device.
    /// </summary>
    [JsonPropertyName("interruptPurchases")]
    public bool? InterruptPurchases { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// How fast the subscriptions of the account renew.
    /// </summary>
    [JsonPropertyName("subscriptionRenewalRate")]
    public SandboxTesterSubscriptionRenewalRate? SubscriptionRenewalRate { get => Get<SandboxTesterSubscriptionRenewalRate?>(); set => Set(value); }
}
