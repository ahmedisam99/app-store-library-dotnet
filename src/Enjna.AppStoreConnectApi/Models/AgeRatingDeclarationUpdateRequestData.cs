using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes an age rating declaration.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ageratingdeclarationupdaterequest/data-data.dictionary"/>
public sealed class AgeRatingDeclarationUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>ageRatingDeclarations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "ageRatingDeclarations";

    /// <summary>
    /// The opaque resource ID of the age rating declaration to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The answers to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public AgeRatingDeclarationUpdateRequestDataAttributes? Attributes { get; set; }
}
