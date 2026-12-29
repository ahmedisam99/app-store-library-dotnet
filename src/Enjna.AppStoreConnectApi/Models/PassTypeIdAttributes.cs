using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Pass Type IDs resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/passtypeid/attributes-data.dictionary"/>
public sealed class PassTypeIdAttributes
{
    /// <summary>
    /// The name of the pass type ID in your developer account.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The identifier itself, such as <c>pass.com.example.trails</c>.
    /// </summary>
    [JsonPropertyName("identifier")]
    public string? Identifier { get; set; }
}
