using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The first version of a Game Center activity, sent in the <c>included</c> array of the request
/// that creates the activity, so that its <c>versions</c> relationship can point at it. Give it an
/// ID of your own, such as <c>${version1}</c>, and reference that ID from the relationship.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivityversioninlinecreate"/>
public sealed class GameCenterActivityVersionInlineCreate
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterActivityVersions</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterActivityVersions";

    /// <summary>
    /// The ID that the <c>versions</c> relationship of the request uses to refer to this version.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// The attributes that describe the version.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterActivityVersionInlineCreateAttributes? Attributes { get; set; }

    /// <summary>
    /// The activity the version belongs to.
    /// </summary>
    [JsonPropertyName("relationships")]
    public GameCenterActivityVersionInlineCreateRelationships? Relationships { get; set; }
}
