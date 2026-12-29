using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a custom product page.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpageupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppCustomProductPageUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The name to know the page by in App Store Connect and App Analytics.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// Whether people can see the page. Set it to <c>false</c> to make its address open the app's
    /// default product page, and to take the page out of search results.
    /// </summary>
    [JsonPropertyName("visible")]
    public bool? Visible { get => Get<bool?>(); set => Set(value); }
}
