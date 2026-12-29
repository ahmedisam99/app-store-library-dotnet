using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a pass type ID.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/passtypeidcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class PassTypeIdCreateRequestDataAttributes
{
    /// <summary>
    /// The name of the pass type ID in your developer account. This attribute is required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// The identifier, such as <c>pass.com.example.trails</c>. You can't change it later. This
    /// attribute is required.
    /// </summary>
    [JsonPropertyName("identifier")]
    public required string Identifier { get; set; }
}
