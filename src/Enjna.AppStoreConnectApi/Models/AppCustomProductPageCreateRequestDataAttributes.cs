using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a custom product page.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpagecreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppCustomProductPageCreateRequestDataAttributes
{
    /// <summary>
    /// The name to know the page by in App Store Connect and App Analytics. This attribute is
    /// required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }
}
