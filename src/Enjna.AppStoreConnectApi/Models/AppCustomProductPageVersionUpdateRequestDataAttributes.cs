using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a custom product page version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpageversionupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppCustomProductPageVersionUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The link that opens the matching place in the app, for people who tap Open on the page. It
    /// needs iOS 18 or iPadOS 18, and works once App Review approved it. A universal link or a
    /// custom URL.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("deepLink")]
    public string? DeepLink { get => Get<string?>(); set => Set(value); }
}
