using System.Text.Json.Serialization;
using Enjna.AppStoreServerLibrary.Models.Enums;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The identifier, type, and per-product roles for a group that a customer belongs to.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/groupentry"/>
public sealed class GroupEntry
{
    /// <summary>
    /// The identifier of the group, which is unique within your app.
    /// </summary>
    [JsonPropertyName("groupId")]
    public string? GroupId { get; set; }

    /// <summary>
    /// The type of the group.
    /// </summary>
    [JsonPropertyName("groupType")]
    public GroupType? GroupType { get; set; }

    /// <summary>
    /// The customer's role for each of your products that the group provides access to.
    /// It's present only for a group of type <see cref="Enums.GroupType.Organization"/>.
    /// </summary>
    [JsonPropertyName("roles")]
    public RoleEntry[]? Roles { get; set; }
}
