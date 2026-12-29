using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to create a custom product page together with its first version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpagecreaterequest"/>
public sealed class AppCustomProductPageCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppCustomProductPageCreateRequestData Data { get; set; }

    /// <summary>
    /// The first version of the page and its localizations, each with the placeholder ID that the
    /// request refers to it by. Every entry is an
    /// <see cref="AppCustomProductPageVersionInlineCreate"/> or an
    /// <see cref="AppCustomProductPageLocalizationInlineCreate"/>, the two types Apple allows here.
    /// This member is required, since a page needs both.
    /// </summary>
    [JsonPropertyName("included")]
    public required IAppCustomProductPageCreateRequestIncludedResource[] Included { get; set; }
}
