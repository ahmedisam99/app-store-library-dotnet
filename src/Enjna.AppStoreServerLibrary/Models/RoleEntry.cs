using System.Text.Json.Serialization;
using Enjna.AppStoreServerLibrary.Models.Enums;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// A customer's role for a single product within a group.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/roleentry"/>
public sealed class RoleEntry
{
    /// <summary>
    /// The product identifier of the in-app purchase that the role applies to.
    /// </summary>
    [JsonPropertyName("productId")]
    public string? ProductId { get; set; }

    /// <summary>
    /// The customer's role for the product.
    /// </summary>
    [JsonPropertyName("role")]
    public GroupRole? Role { get; set; }
}
